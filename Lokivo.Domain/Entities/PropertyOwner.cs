using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class PropertyOwner : Person
    {
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public List<Property> Properties { get; set; } = new();


    }
}
