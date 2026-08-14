using System.Linq;
using Domain.Invoice;
using FluentValidation;

namespace Domain.Batch.Validators
{
    public class BatchValidator : AbstractValidator<Batch>
    {
        public BatchValidator()
        {
            RuleFor(batch => batch.Documentos)
                .Must(documentos => !DuplicateDocumentsChecker.GetDuplicates(documentos).Any())
                .WithMessage("existem documentos duplicados no lote");
        }
    }
}
