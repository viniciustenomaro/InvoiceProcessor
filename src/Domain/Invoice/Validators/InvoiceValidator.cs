using FluentValidation;

namespace Domain.Invoice.Validators
{
    public class InvoiceValidator : AbstractValidator<InvoiceInput>
    {
        private readonly string[] AllowedTypes = ["NFE"];
        private const int MaxCNPJLength = 14;

        public InvoiceValidator()
        {
            RuleFor(prop => prop.Tipo).NotEmpty()
                .WithMessage("tipo nao informado");

            RuleFor(prop => prop.Tipo).Must(value => AllowedTypes.Contains(value?.Trim(), StringComparer.OrdinalIgnoreCase))
                .WithMessage("tipo nao aceito");

            RuleFor(prop => prop.Numero).NotEmpty()
                .WithMessage("numero nao informado");

            RuleFor(prop => prop.Serie).NotEmpty()
                .WithMessage("serie nao informado");

            RuleFor(prop => prop.Valor).NotEmpty()
                .WithMessage("valor deve ser maior que zero")
                .GreaterThan(0)
                .WithMessage("valor deve ser maior que zero");

            RuleFor(prop => prop.CnpjEmitente).Must(BeAValidCNPJ)
                .WithMessage("cnpjEmitente invalido");

            RuleFor(prop => prop.CnpjDestinatario).Must(BeAValidCNPJ).When(prop => !string.IsNullOrEmpty(prop.CnpjDestinatario?.Trim()))
                .WithMessage("cnpjDestinatario invalido");

            RuleFor(prop => prop.DataEmissao).NotEmpty()
                .WithMessage("data invalida");
        }

        private bool BeAValidCNPJ(string? cnpj)
            => IsNumeric(cnpj) && cnpj?.Length == MaxCNPJLength;

        private static bool IsNumeric(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] < '0' || value[i] > '9')
                    return false;
            }

            return true;
        }
    }
}