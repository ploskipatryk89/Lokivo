using FluentValidation;
using Lokivo.Application.Features.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Common.Validators
{
    public class AddressValidator : AbstractValidator<AddressDto>
    {
        public AddressValidator()
        {
            RuleFor(a => a.Land)
                .NotEmpty().WithMessage("Państwo jest wymagane");

            RuleFor(a => a.City)
                .NotEmpty().WithMessage("Miasto jest wymagane");

            RuleFor(a => a.PostalCode)
                .NotEmpty().WithMessage("Kod pocztowy jest wymagany");

            RuleFor(a => a.Street)
                .NotEmpty().WithMessage("Ulica jest wymagana");

            RuleFor(a => a.HouseNumber)
                .NotEmpty().WithMessage("Numer domu jest wymagany");

            
        }
    }
}
