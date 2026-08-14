namespace Domain.Batch.Results
{
    public class BatchErrorResult
    {
        public required string Arquivo { get; set; }
        public required string Erro { get; set; }
    }
}
