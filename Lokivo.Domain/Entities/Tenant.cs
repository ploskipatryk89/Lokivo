using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Tenant : Person
    {
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        

        public string? Pesel { get; set; }
        public string? IdCardNumber { get; set; }
        public string? Notes { get; set; }

        public List<LeaseTenant> LeaseTenants { get; set; } = new();

        public List<MaintenanceRequest> MaintenanceRequests { get; set; } = new();
    }
}
