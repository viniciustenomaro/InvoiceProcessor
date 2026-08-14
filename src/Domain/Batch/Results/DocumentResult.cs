using System.Collections.Generic;

namespace Domain.Batch.Results
{
    public class DocumentResult
    {
        public string? Id { get; set; }
        public required string Status { get; set; }
        public required List<string> Erros { get; set; }
    }
}
