using Domain.Batch;
using Domain.Invoice;

namespace Domain.Tests.Batch
{
    public class DuplicateDocumentsCheckerTests
    {
        private static InvoiceInput CreateInvoice(string id, string tipo = "NFE", string cnpjEmitente = "12345678000195", string serie = "1", string numero = "100")
            => new()
            {
                Id = id,
                Tipo = tipo,
                CnpjEmitente = cnpjEmitente,
                Serie = serie,
                Numero = numero
            };

        [Fact]
        public void GetDuplicates_ReturnsBothDocuments_When_TipoCnpjEmitenteSerieAndNumeroMatch()
        {
            var docA = CreateInvoice("DOC-A");
            var docB = CreateInvoice("DOC-B");

            var duplicates = DuplicateDocumentsChecker.GetDuplicates([docA, docB]).ToList();

            Assert.Equal(2, duplicates.Count);
            Assert.Contains(docA, duplicates);
            Assert.Contains(docB, duplicates);
        }

        [Fact]
        public void GetDuplicates_ReturnsEmpty_When_NoDocumentsShareTheSameKey()
        {
            var docA = CreateInvoice("DOC-A", numero: "100");
            var docB = CreateInvoice("DOC-B", numero: "200");

            var duplicates = DuplicateDocumentsChecker.GetDuplicates([docA, docB]);

            Assert.Empty(duplicates);
        }

        [Theory]
        [InlineData("tipo")]
        [InlineData("cnpjEmitente")]
        [InlineData("serie")]
        [InlineData("numero")]
        public void GetDuplicates_TreatsDocumentsAsDistinct_When_AnySingleKeyFieldDiffers(string fieldToChange)
        {
            var docA = CreateInvoice("DOC-A");
            var docB = fieldToChange switch
            {
                "tipo" => CreateInvoice("DOC-B", tipo: "NFCE"),
                "cnpjEmitente" => CreateInvoice("DOC-B", cnpjEmitente: "98765432000110"),
                "serie" => CreateInvoice("DOC-B", serie: "2"),
                "numero" => CreateInvoice("DOC-B", numero: "999"),
                _ => throw new ArgumentOutOfRangeException(nameof(fieldToChange))
            };

            var duplicates = DuplicateDocumentsChecker.GetDuplicates([docA, docB]);

            Assert.Empty(duplicates);
        }

        [Fact]
        public void GetDuplicates_OnlyReturnsDocumentsThatBelongToADuplicateGroup()
        {
            var docA = CreateInvoice("DOC-A", numero: "100");
            var docB = CreateInvoice("DOC-B", numero: "100");
            var docC = CreateInvoice("DOC-C", numero: "300");

            var duplicates = DuplicateDocumentsChecker.GetDuplicates([docA, docB, docC]).ToList();

            Assert.Equal(2, duplicates.Count);
            Assert.DoesNotContain(docC, duplicates);
        }
    }
}
