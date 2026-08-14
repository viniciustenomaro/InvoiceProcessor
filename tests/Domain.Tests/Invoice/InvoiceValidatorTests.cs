using Domain.Invoice;
using Domain.Invoice.Validators;
using FluentValidation.TestHelper;

namespace Domain.Tests.Invoice
{
    public class InvoiceValidatorTests
    {
        private readonly InvoiceValidator _validator = new();

        private static InvoiceInput CreateValidInvoice() => new()
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "12345",
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = "12345678000195",
            CnpjDestinatario = "98765432000110",
            DataEmissao = new DateTime(2026, 4, 10)
        };

        [Fact]
        public void Should_NotHaveAnyErrors_When_InvoiceIsValid()
        {
            var invoice = CreateValidInvoice();

            var result = _validator.TestValidate(invoice);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Should_HaveError_When_TipoIsNotInformed(string? tipo)
        {
            var invoice = CreateValidInvoice();
            invoice.Tipo = tipo;

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.Tipo)
                .WithErrorMessage("tipo nao informado");
        }

        [Fact]
        public void Should_HaveError_When_TipoIsNotAllowed()
        {
            var invoice = CreateValidInvoice();
            invoice.Tipo = "NFSE";

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.Tipo)
                .WithErrorMessage("tipo nao aceito");
        }

        [Theory]
        [InlineData("nfe")]
        [InlineData("Nfe")]
        [InlineData("NFE")]
        public void Should_NotHaveError_When_TipoIsAllowed_RegardlessOfCasing(string tipo)
        {
            var invoice = CreateValidInvoice();
            invoice.Tipo = tipo;

            var result = _validator.TestValidate(invoice);

            result.ShouldNotHaveValidationErrorFor(x => x.Tipo);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Should_HaveError_When_NumeroIsNotInformed(string? numero)
        {
            var invoice = CreateValidInvoice();
            invoice.Numero = numero;

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.Numero)
                .WithErrorMessage("numero nao informado");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Should_HaveError_When_SerieIsNotInformed(string? serie)
        {
            var invoice = CreateValidInvoice();
            invoice.Serie = serie;

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.Serie)
                .WithErrorMessage("serie nao informado");
        }

        public static IEnumerable<object?[]> NonPositiveValores =>
        [
            [null],
            [0m],
            [-10m]
        ];

        [Theory]
        [MemberData(nameof(NonPositiveValores))]
        public void Should_HaveError_When_ValorIsNotGreaterThanZero(decimal? valor)
        {
            var invoice = CreateValidInvoice();
            invoice.Valor = valor;

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.Valor)
                .WithErrorMessage("valor deve ser maior que zero");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("111")]
        [InlineData("1234567800019A")]
        public void Should_HaveError_When_CnpjEmitenteIsInvalid(string? cnpj)
        {
            var invoice = CreateValidInvoice();
            invoice.CnpjEmitente = cnpj;

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.CnpjEmitente)
                .WithErrorMessage("cnpjEmitente invalido");
        }

        [Fact]
        public void Should_HaveError_When_CnpjDestinatarioIsInvalid_AndProvided()
        {
            var invoice = CreateValidInvoice();
            invoice.CnpjDestinatario = "222";

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.CnpjDestinatario)
                .WithErrorMessage("cnpjDestinatario invalido");
        }

        [Fact]
        public void Should_NotHaveError_When_CnpjDestinatarioIsNotInformed()
        {
            var invoice = CreateValidInvoice();
            invoice.CnpjDestinatario = null;

            var result = _validator.TestValidate(invoice);

            result.ShouldNotHaveValidationErrorFor(x => x.CnpjDestinatario);
        }

        [Fact]
        public void Should_HaveError_When_DataEmissaoIsNotInformed()
        {
            var invoice = CreateValidInvoice();
            invoice.DataEmissao = null;

            var result = _validator.TestValidate(invoice);

            result.ShouldHaveValidationErrorFor(x => x.DataEmissao)
                .WithErrorMessage("data invalida");
        }
    }
}
