using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Abstractions
{
    public sealed record IdentityOperationResult
    (
       bool Succeeded,
    IReadOnlyList<string> Errors,
    Guid? UserId = null
     );
        
    
}
