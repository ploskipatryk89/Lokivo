using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Technician : Employee
    {
        public ContractorSpecialization Specialization { get; set; } = ContractorSpecialization.General;
        public List<MaintenanceRequest> AssignedRequests { get; set; } = new();
    }
}
