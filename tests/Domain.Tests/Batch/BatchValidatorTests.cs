using Domain.Batch.Validators;
using Domain.Invoice;
using FluentValidation.TestHelper;

namespace Domain.Tests.Batch
{
    public class BatchValidatorTests
    {
        private readonly BatchValidator _validator = new();

        private static InvoiceInput CreateInvoice(string id, string numero)
            => new()
            {
                Id = id,
                Tipo = "NFE",
                CnpjEmitente = "12345678000195",
                Serie = "1",
                Numero = numero
            };

        [Fact]
        public void Should_HaveError_When_BatchHasDuplicateDocuments()
        {
            var batch = new Domain.Batch.Batch
            {
                LoteId = "LOTE-001",
                Documentos = [CreateInvoice("DOC-A", "100"), CreateInvoice("DOC-B", "100")]
            };

            var result = _validator.TestValidate(batch);

            result.ShouldHaveValidationErrorFor(x => x.Documentos)
                .WithErrorMessage("existem documentos duplicados no lote");
        }

        [Fact]
        public void Should_NotHaveError_When_BatchHasNoDuplicateDocuments()
        {
            var batch = new Domain.Batch.Batch
            {
                LoteId = "LOTE-001",
                Documentos = [CreateInvoice("DOC-A", "100"), CreateInvoice("DOC-B", "200")]
            };

            var result = _validator.TestValidate(batch);

            result.ShouldNotHaveValidationErrorFor(x => x.Documentos);
        }
    }
}
