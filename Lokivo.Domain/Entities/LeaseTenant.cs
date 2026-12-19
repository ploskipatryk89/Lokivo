using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class LeaseTenant : BaseEntity 
    {
        public Guid LeaseId { get; set; }
        public Lease Lease { get; set; }
        public Guid TenantId { get; set; }
        public Tenant Tenant { get; set; }
        public bool IsPrimary { get; set; }
    }
}
