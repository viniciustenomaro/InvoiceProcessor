using System.Collections.Generic;

namespace Domain.Batch.Results
{
    public class BatchResult
    {
        public required string LoteId { get; set; }
        public int TotalDocumentos { get; set; }
        public int Validos { get; set; }
        public int Invalidos { get; set; }
        public required List<DocumentResult> Documentos { get; set; }
    }
}
