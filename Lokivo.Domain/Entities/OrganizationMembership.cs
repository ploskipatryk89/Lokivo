using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class OrganizationMembership : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid OrganizationId { get; set; }

        public Organization Organization { get; set; }
        public OrganizationRole Role { get; set; }

    }
}
