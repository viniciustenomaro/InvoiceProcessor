using System.Collections.Generic;
using System.Linq;
using Domain.Invoice;

namespace Domain.Batch
{
    public static class DuplicateDocumentsChecker
    {
        public static IEnumerable<InvoiceInput> GetDuplicates(IEnumerable<InvoiceInput> documentos)
            => documentos
                .GroupBy(doc => (doc.Tipo, doc.CnpjEmitente, doc.Serie, doc.Numero))
                .Where(group => group.Count() > 1)
                .SelectMany(group => group);
    }
}
