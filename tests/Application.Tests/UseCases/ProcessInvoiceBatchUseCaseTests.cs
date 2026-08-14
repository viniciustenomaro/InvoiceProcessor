using System.Text;
using System.Text.Json;
using Application.Configuration;
using Application.Interfaces;
using Application.Services;
using Application.UseCases;
using Domain.Batch.Results;
using Moq;

namespace Application.Tests.UseCases
{
    public class ProcessInvoiceBatchUseCaseTests
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly Mock<IFileReader> _fileReaderMock = new();
        private readonly Mock<IFileWriter> _fileWriterMock = new();
        private string? _capturedContent;

        private ProcessInvoiceBatchUseCase CreateUseCase(int maxBatchSize = 50)
        {
            _fileWriterMock
                .Setup(writer => writer.WriteFileAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((_, content) => _capturedContent = content)
                .Returns(Task.CompletedTask);

            var consolidatedResumeService = new ConsolidatedResumeService(_fileWriterMock.Object);
            var options = new BatchProcessingOptions { MaxBatchSize = maxBatchSize };

            return new ProcessInvoiceBatchUseCase(_fileReaderMock.Object, consolidatedResumeService, options);
        }

        private void SetupFileContent(string json)
            => _fileReaderMock
                .Setup(reader => reader.ReadFileAsync(It.IsAny<string>()))
                .ReturnsAsync(new MemoryStream(Encoding.UTF8.GetBytes(json)));

        [Fact]
        public async Task ExecuteAsync_ProducesConsolidatedResult_WithValidAndInvalidDocuments()
        {
            const string json = """
                {
                    "loteId": "LOTE-001",
                    "documentos": [
                        {
                            "id": "DOC-001",
                            "tipo": "NFE",
                            "numero": "12345",
                            "serie": "1",
                            "valor": 1500.50,
                            "cnpjEmitente": "12345678000195",
                            "cnpjDestinatario": "98765432000110",
                            "dataEmissao": "2026-04-10"
                        },
                        {
                            "id": "DOC-002",
                            "tipo": "NFE",
                            "numero": "",
                            "serie": "1",
                            "valor": -10,
                            "cnpjEmitente": "111",
                            "cnpjDestinatario": "222",
                            "dataEmissao": "2026-04-10"
                        }
                    ]
                }
                """;
            SetupFileContent(json);
            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("expected_input.json");

            var result = JsonSerializer.Deserialize<BatchResult>(_capturedContent!, JsonOptions);
            Assert.NotNull(result);
            Assert.Equal("LOTE-001", result!.LoteId);
            Assert.Equal(2, result.TotalDocumentos);
            Assert.Equal(1, result.Validos);
            Assert.Equal(1, result.Invalidos);

            var validDoc = result.Documentos.Single(doc => doc.Id == "DOC-001");
            Assert.Equal(DocumentStatus.Valido, validDoc.Status);
            Assert.Empty(validDoc.Erros);

            var invalidDoc = result.Documentos.Single(doc => doc.Id == "DOC-002");
            Assert.Equal(DocumentStatus.Invalido, invalidDoc.Status);
            Assert.Equal(
                ["numero nao informado", "valor deve ser maior que zero", "cnpjEmitente invalido", "cnpjDestinatario invalido"],
                invalidDoc.Erros);
        }

        [Fact]
        public async Task ExecuteAsync_MarksBothDocuments_AsInvalid_When_KeyFieldsAreDuplicated()
        {
            const string json = """
                {
                    "loteId": "LOTE-DUP",
                    "documentos": [
                        { "id": "DOC-A", "tipo": "NFE", "numero": "111", "serie": "1", "valor": 100, "cnpjEmitente": "12345678000195", "dataEmissao": "2026-04-10" },
                        { "id": "DOC-B", "tipo": "NFE", "numero": "111", "serie": "1", "valor": 200, "cnpjEmitente": "12345678000195", "dataEmissao": "2026-04-10" }
                    ]
                }
                """;
            SetupFileContent(json);
            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("input.json");

            var result = JsonSerializer.Deserialize<BatchResult>(_capturedContent!, JsonOptions)!;
            Assert.All(result.Documentos, doc =>
            {
                Assert.Equal(DocumentStatus.Invalido, doc.Status);
                Assert.Contains("documento duplicado no lote", doc.Erros);
            });
        }

        [Fact]
        public async Task ExecuteAsync_StillDetectsDuplicates_When_DocumentsFallInDifferentProcessingChunks()
        {
            const string json = """
                {
                    "loteId": "LOTE-DUP",
                    "documentos": [
                        { "id": "DOC-A", "tipo": "NFE", "numero": "111", "serie": "1", "valor": 100, "cnpjEmitente": "12345678000195", "dataEmissao": "2026-04-10" },
                        { "id": "DOC-B", "tipo": "NFE", "numero": "222", "serie": "1", "valor": 200, "cnpjEmitente": "12345678000195", "dataEmissao": "2026-04-10" },
                        { "id": "DOC-C", "tipo": "NFE", "numero": "111", "serie": "1", "valor": 300, "cnpjEmitente": "12345678000195", "dataEmissao": "2026-04-10" }
                    ]
                }
                """;
            SetupFileContent(json);
            var useCase = CreateUseCase(maxBatchSize: 1);

            await useCase.ExecuteAsync("input.json");

            var result = JsonSerializer.Deserialize<BatchResult>(_capturedContent!, JsonOptions)!;
            Assert.Equal(DocumentStatus.Invalido, result.Documentos.Single(doc => doc.Id == "DOC-A").Status);
            Assert.Equal(DocumentStatus.Invalido, result.Documentos.Single(doc => doc.Id == "DOC-C").Status);
            Assert.Equal(DocumentStatus.Valido, result.Documentos.Single(doc => doc.Id == "DOC-B").Status);
        }

        [Fact]
        public async Task ExecuteAsync_WritesErrorResult_When_FileReaderThrows()
        {
            _fileWriterMock
                .Setup(writer => writer.WriteFileAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((_, content) => _capturedContent = content)
                .Returns(Task.CompletedTask);

            _fileReaderMock
                .Setup(reader => reader.ReadFileAsync(It.IsAny<string>()))
                .ThrowsAsync(new FileNotFoundException("arquivo nao encontrado: caminho/invalido.json"));

            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("caminho/invalido.json");

            var errorResult = JsonSerializer.Deserialize<BatchErrorResult>(_capturedContent!, JsonOptions)!;
            Assert.Equal("caminho/invalido.json", errorResult.Arquivo);
            Assert.Equal("arquivo nao encontrado: caminho/invalido.json", errorResult.Erro);
        }

        [Fact]
        public async Task ExecuteAsync_WritesErrorResult_When_JsonIsMalformed()
        {
            SetupFileContent("{ invalid json");
            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("malformado.json");

            var errorResult = JsonSerializer.Deserialize<BatchErrorResult>(_capturedContent!, JsonOptions)!;
            Assert.Equal("malformado.json", errorResult.Arquivo);
            Assert.False(string.IsNullOrWhiteSpace(errorResult.Erro));
        }

        [Fact]
        public async Task ExecuteAsync_WritesErrorResult_When_DeserializedBatchIsNull()
        {
            SetupFileContent("null");
            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("vazio.json");

            var errorResult = JsonSerializer.Deserialize<BatchErrorResult>(_capturedContent!, JsonOptions)!;
            Assert.Equal("vazio.json", errorResult.Arquivo);
            Assert.Equal("não foi possivel deserializar o conteudo do arquivo.", errorResult.Erro);
        }

        [Fact]
        public async Task ExecuteAsync_WritesErrorResult_When_FileIsEmpty()
        {
            SetupFileContent(string.Empty);
            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("arquivo-vazio.json");

            var errorResult = JsonSerializer.Deserialize<BatchErrorResult>(_capturedContent!, JsonOptions)!;
            Assert.Equal("arquivo-vazio.json", errorResult.Arquivo);
            Assert.False(string.IsNullOrWhiteSpace(errorResult.Erro));
        }

        [Fact]
        public async Task ExecuteAsync_ProducesEmptyConsolidatedResult_When_BatchHasNoDocuments()
        {
            const string json = """
                {
                    "loteId": "LOTE-SEM-DOCUMENTOS",
                    "documentos": []
                }
                """;
            SetupFileContent(json);
            var useCase = CreateUseCase();

            await useCase.ExecuteAsync("lote-sem-documentos.json");

            var result = JsonSerializer.Deserialize<BatchResult>(_capturedContent!, JsonOptions)!;
            Assert.Equal("LOTE-SEM-DOCUMENTOS", result.LoteId);
            Assert.Equal(0, result.TotalDocumentos);
            Assert.Equal(0, result.Validos);
            Assert.Equal(0, result.Invalidos);
            Assert.Empty(result.Documentos);
        }
    }
}
