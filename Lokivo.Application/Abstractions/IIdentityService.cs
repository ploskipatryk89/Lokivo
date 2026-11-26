using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Abstractions
{
    public interface IIdentityService
    {
       

        Task<IdentityOperationResult> CreateUserAsync(string FirstName, string LastName, string Email, string Password);
    }
}
