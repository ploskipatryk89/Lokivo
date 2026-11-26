using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityOperationResult> CreateUserAsync(string firstName, string lastName, string email, string password)
        {
            var user = new ApplicationUser
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = email,
                Email = email,
                
            };

            var userEmail = await _userManager.FindByEmailAsync(user.Email);

            if (userEmail != null)
            {
                throw new ConflictException($"Uzytkownik o adresie email {user.Email} juz istnieje");

            }
            var result = await _userManager.CreateAsync(user, password);

            return new IdentityOperationResult(
          result.Succeeded,
          result.Errors.Select(e => e.Description).ToList(),
          result.Succeeded ? user.Id : null
      );
        }

       
    }
}
