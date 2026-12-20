
using Lokivo.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace Lokivo.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
      
        public Guid? OrganizationId { get; set; }
        public Organization? Organization { get; set; }
        public Address? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid PersonId { get; set; }
        public Person Person { get; set; }
    }
}
