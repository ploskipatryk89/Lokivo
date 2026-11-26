using FluentValidation;
using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization
{
    public class RegisterUserAndOrganizationCommandValidator : AbstractValidator<RegisterUserAndOrganizationCommand>
    {
        public RegisterUserAndOrganizationCommandValidator()
        {
            RuleFor(r => r.Type)
                .IsInEnum()
                .NotEmpty().WithMessage("Typ uzytkownika jest wymagany")
                .IsInEnum();

            RuleFor(r => r.FirstName)
                .NotEmpty().WithMessage("Imię użytkownika jest wymagane")
                .MaximumLength(100).WithMessage("Maksymalna długość to 100 znaków");

            RuleFor(r => r.LastName)
                .NotEmpty().WithMessage("Nazwisko użytkownika jest wymagane")
                .MaximumLength(100).WithMessage("Maksymalna długość to 100 znaków");

            RuleFor(r => r.Email)
                .NotEmpty().WithMessage("Adres e-mail jest wymagany")
                .EmailAddress().WithMessage("Nie poprawny formaz adresu e-mail");
                

            RuleFor(r => r.Password)
               .NotEmpty().WithMessage("Hasło jest wymagane")
               .Equal(r => r.RepeatedPassword).WithMessage("Hasła nie są takie same");

            RuleFor(r => r.RepeatedPassword)
               .NotEmpty().WithMessage("Powtórzenie Hasła jest wymagane");

            RuleFor(r => r.OrganizationName)
             .NotEmpty().WithMessage("Nazwa organizacji jest wymagana")
            .When(r => r.Type == Domain.Enums.OrganizationType.Company);

            RuleFor(r => r.TaxNumber)
                .NotEmpty()
                .WithMessage("Numer podatkowy dla firmy jest wymagany")
                .Must(isTaxNumberValid).WithMessage("Numer podatkowy musi mieć dokładnie 10 znaków")
              .When(r => r.Type == Domain.Enums.OrganizationType.Company);

            RuleFor(r => r.model)
            .IsInEnum()
            .WithMessage("Nieprawidłowy model zarządzania")
            .When(r => r.Type == OrganizationType.Company);

        }

        private bool isTaxNumberValid(string? taxNumber)
        {
            return taxNumber is not null && taxNumber.Length == 10;
        }

    }
}
