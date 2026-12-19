using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Adres email jest wymagany")
                .EmailAddress()
                .WithMessage("Podaj prawidłowy adres email");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Hasło jest wymagane");
                
                
        }
    }
}
