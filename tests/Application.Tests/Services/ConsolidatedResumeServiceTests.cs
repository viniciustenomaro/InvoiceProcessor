using Application.Interfaces;
using Application.Services;
using Domain.Batch.Results;
using Moq;

namespace Application.Tests.Services
{
    public class ConsolidatedResumeServiceTests
    {
        private readonly Mock<IFileWriter> _fileWriterMock = new();

        [Fact]
        public async Task WriteAsync_WritesFile_UnderOutputFolder_WithConsolidatedResumeNamePattern()
        {
            string? capturedPath = null;

            _fileWriterMock
                .Setup(writer => writer.WriteFileAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((path, _) => capturedPath = path)
                .Returns(Task.CompletedTask);

            var service = new ConsolidatedResumeService(_fileWriterMock.Object);
            var result = new BatchErrorResult { Arquivo = "arquivo.json", Erro = "erro qualquer" };

            await service.WriteAsync(result);

            Assert.NotNull(capturedPath);
            Assert.Contains($"{Path.DirectorySeparatorChar}output{Path.DirectorySeparatorChar}", capturedPath);
            Assert.Matches(@"consolidated_resume_\d{14}\.json$", capturedPath!);
        }

        [Fact]
        public async Task WriteAsync_SerializesResult_UsingCamelCasePropertyNames()
        {
            string? capturedContent = null;

            _fileWriterMock
                .Setup(writer => writer.WriteFileAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string>((_, content) => capturedContent = content)
                .Returns(Task.CompletedTask);

            var service = new ConsolidatedResumeService(_fileWriterMock.Object);
            var result = new BatchErrorResult { Arquivo = "entrada.json", Erro = "arquivo nao encontrado" };

            await service.WriteAsync(result);

            Assert.NotNull(capturedContent);
            Assert.Contains("\"arquivo\": \"entrada.json\"", capturedContent);
            Assert.Contains("\"erro\": \"arquivo nao encontrado\"", capturedContent);
        }

        [Fact]
        public async Task WriteAsync_CallsFileWriter_ExactlyOnce()
        {
            _fileWriterMock
                .Setup(writer => writer.WriteFileAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var service = new ConsolidatedResumeService(_fileWriterMock.Object);

            await service.WriteAsync(new BatchErrorResult { Arquivo = "a.json", Erro = "e" });

            _fileWriterMock.Verify(writer => writer.WriteFileAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }
    }
}
