using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public abstract class Person : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public Guid? AddressId { get; set; }
        public Address? Address { get; set; }
        
        public Guid? UserId { get; set; }
    }
}
