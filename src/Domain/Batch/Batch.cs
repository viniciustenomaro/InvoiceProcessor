using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Invoice;

namespace Domain.Batch
{
    public class Batch
    {
        public required string LoteId { get; set; }
        public required List<InvoiceInput> Documentos { get; set; }
    }
}