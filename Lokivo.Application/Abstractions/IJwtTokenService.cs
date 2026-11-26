using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Abstractions
{
    public interface IJwtTokenService
    {
        Task<string> GenerateTokenAsync(Guid userId);
    }
}
