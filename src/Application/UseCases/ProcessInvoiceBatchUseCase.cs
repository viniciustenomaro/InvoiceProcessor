using System.Text.Json;
using Application.Configuration;
using Application.Interfaces;
using Application.Json;
using Application.Services;
using Domain.Batch;
using Domain.Batch.Results;
using Domain.Invoice;
using Domain.Invoice.Validators;

namespace Application.UseCases
{
    public class ProcessInvoiceBatchUseCase(IFileReader fileReader, ConsolidatedResumeService consolidatedResumeService, BatchProcessingOptions options)
    {
        private readonly IFileReader _fileReader = fileReader;
        private readonly ConsolidatedResumeService _consolidatedResumeService = consolidatedResumeService;
        private readonly InvoiceValidator _invoiceValidator = new InvoiceValidator();
        private readonly int _maxBatchSize = options.MaxBatchSize;

        public async Task ExecuteAsync(string path)
        {
            try
            {
                Batch batch = await ReadBatchAsync(path);

                List<DocumentResult> documentResults = ProcessDocumentsInChunks(batch.Documentos);

                BatchResult consolidatedResult = BuildConsolidatedResult(batch.LoteId, documentResults);

                await _consolidatedResumeService.WriteAsync(consolidatedResult);
            }
            catch (Exception ex)
            {
                var errorResult = new BatchErrorResult
                {
                    Arquivo = path,
                    Erro = ex.Message
                };

                await _consolidatedResumeService.WriteAsync(errorResult);
            }
        }

        private async Task<Batch> ReadBatchAsync(string path)
        {
            using Stream stream = await _fileReader.ReadFileAsync(path);
            return await DeserializeBatchAsync(stream);
        }

        private static async Task<Batch> DeserializeBatchAsync(Stream stream)
        {
            return await JsonSerializer.DeserializeAsync<Batch>(stream, JsonDefaults.Options)
                ?? throw new Exception("não foi possivel deserializar o conteudo do arquivo.");
        }

        private List<DocumentResult> ProcessDocumentsInChunks(List<InvoiceInput> documentos)
        {
            HashSet<string> duplicateIds = DuplicateDocumentsChecker.GetDuplicates(documentos)
                .Select(doc => doc.Id ?? string.Empty)
                .ToHashSet();

            var results = new List<DocumentResult>();

            foreach (InvoiceInput[] chunk in documentos.Chunk(_maxBatchSize))
                results.AddRange(chunk.Select(invoice => ProcessDocument(invoice, duplicateIds)));

            return results;
        }

        private DocumentResult ProcessDocument(InvoiceInput invoice, HashSet<string> duplicateIds)
        {
            var erros = _invoiceValidator.Validate(invoice).Errors
                .Select(error => error.ErrorMessage)
                .ToList();

            if (invoice.Id is not null && duplicateIds.Contains(invoice.Id))
                erros.Add("documento duplicado no lote");

            return new DocumentResult
            {
                Id = invoice.Id,
                Status = erros.Count == 0 ? DocumentStatus.Valido : DocumentStatus.Invalido,
                Erros = erros
            };
        }

        private static BatchResult BuildConsolidatedResult(string loteId, List<DocumentResult> documentResults)
        {
            return new BatchResult
            {
                LoteId = loteId,
                TotalDocumentos = documentResults.Count,
                Validos = documentResults.Count(doc => doc.Status == DocumentStatus.Valido),
                Invalidos = documentResults.Count(doc => doc.Status == DocumentStatus.Invalido),
                Documentos = documentResults
            };
        }
    }
}
