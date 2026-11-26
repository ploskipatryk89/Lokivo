using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Identity
{
    public class PolishIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
        => new()
        {
            Code = nameof(PasswordTooShort),
            Description = $"Hasło musi zawierać conajmniej {length} znaków"
        };

        public override IdentityError PasswordRequiresDigit()
        => new()
        {
            Code = nameof(PasswordRequiresDigit),
            Description = "Hasło musi zawierać co najmniej jedną cyfrę."

        };

        public override IdentityError PasswordRequiresLower()
            => new()
        {
            Code = nameof(PasswordRequiresLower),
            Description = "Hasło musi zawierać co najmniej jedną małą literę."
        };

        public override IdentityError PasswordRequiresUpper()
       => new()
       {
           Code = nameof(PasswordRequiresUpper),
           Description = "Hasło musi zawierać co najmniej jedną wielką literę."
       };

        public override IdentityError PasswordRequiresNonAlphanumeric()
        => new()
        {
            Code = nameof(PasswordRequiresNonAlphanumeric),
            Description = "Hasło musi zawierać co najmniej jeden znak specjalny."
        };

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
            => new()
            {
                Code = nameof(PasswordRequiresUniqueChars),
                Description = $"Hasło musi zawierać co najmniej {uniqueChars} różnych znaków."
            };

        public override IdentityError DuplicateEmail(string email)
            => new()
            {
                Code = nameof(DuplicateEmail),
                Description = "Użytkownik z podanym adresem e-mail już istnieje."
            };

        public override IdentityError DuplicateUserName(string userName)
            => new()
            {
                Code = nameof(DuplicateUserName),
                Description = "Użytkownik z podaną nazwą już istnieje."
            };

        public override IdentityError InvalidEmail(string? email)
            => new()
            {
                Code = nameof(InvalidEmail),
                Description = "Podany adres e-mail jest nieprawidłowy."
            };




    }
}
