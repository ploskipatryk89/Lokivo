using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.UpdatePropertyOwner
{
    public class UpdatePropertyOwnerCommandValidator : AbstractValidator<UpdatePropertyOwnerCommand>
    {
        public UpdatePropertyOwnerCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Id klienta jest wymagane.");

            RuleFor(c => c.FirstName)
               .NotEmpty().WithMessage("Imie jest wymagane")
               .MaximumLength(100).WithMessage("Maksymalna długość znaków to 100");


            RuleFor(c => c.LastName)
               .NotEmpty().WithMessage("Nazwisko jest wymagane")
               .MaximumLength(100).WithMessage("Maksymalna długość znaków to 100");

            RuleFor(c => c.ContactEmail)
               .NotEmpty().WithMessage("Email jest wymagany")
               .MaximumLength(100).WithMessage("Maksymalna długość znaków to 256")
               .MinimumLength(5).WithMessage("Minimalna długość znaków to 5");

            RuleFor(c => c.PhoneNumber)
                .MinimumLength(9).WithMessage("Minimalna dugość to 9 znaków")
                .MaximumLength(100).WithMessage("Maksymalna długość znaków to 100");
        }
    }
}
