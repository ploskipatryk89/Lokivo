using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Organization : BaseEntity
    {

        public OrganizationType OrganizationType { get; set; }
        public ManagementModel ManagementModel { get; set; }
        public List<Lease> Leases { get; set; } = new();
        public List<MaintenanceRequest> MaintenanceRequests { get; set; } = new();

        public List<Property> Properties { get; set; } = new();
        public List<PropertyOwner> PropertyOwners { get; set; } = new();

        public List<Tenant> Tenants { get; set; } = new();
        
    }
}
