namespace Domain.Invoice
{
    public class InvoiceInput
    {
        public string? Id { get; set; }
        public string? Tipo { get; set; }
        public string? Numero { get; set; }
        public string? Serie { get; set; }
        public decimal? Valor { get; set; }
        public string? CnpjEmitente { get; set; }
        public string? CnpjDestinatario { get; set; }
        public DateTime? DataEmissao { get; set; }
    }
}