
using AvtoCars.Api.Models;
using FluentValidation;

namespace AvtoCars.Api
{
    public class AddCarRequestValidator : AbstractValidator<AddCarRequest>
    {
        private static readonly string[] AllowedCurrencies = { "USD", "EUR", "UAH" };

        public AddCarRequestValidator()
        {
            // синтаксична перевірка + семантична
            RuleFor(x => x.VinCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("VIN-код обов'язковий")
                .Length(17).WithMessage("VIN-код має містити рівно 17 символів")
                .Must(v => !v.ToUpper().Any(ch => "IOQ".Contains(ch)))
                    .WithMessage("VIN-код не може містити літери I, O, Q");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Ціна має бути більшою за 0")
                .LessThanOrEqualTo(10_000_000).WithMessage("Ціна занадто велика");

            // семантична перевірка: допустимі валюти
            RuleFor(x => x.Currency)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Валюта обов'язкова")
                .Must(c => AllowedCurrencies.Contains(c.ToUpper()))
                    .WithMessage("Дозволені валюти: USD, EUR, UAH");
        }
    }
}
