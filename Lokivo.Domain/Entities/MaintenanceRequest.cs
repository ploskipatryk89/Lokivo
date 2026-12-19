using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class MaintenanceRequest : BaseEntity
    {
        public string RequestNumber { get; set; }
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set;}
        public Guid PropertyId { get; set; }
        public Property Property { get; set; }
        public Guid? ReportedByTenantId { get; set; }
        public Tenant? ReportedByTenant { get; set; }

        public Guid? RoomId { get; set; }
        public Room? Room { get; set; }

        public Guid? EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }

        public Guid? AssignedTechnicianId { get; set; }
        public Technician? AssignedTechnician { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ContractorSpecialization Category { get; set; } = ContractorSpecialization.General;
        public MaintenancePriority Priority { get; set; } = MaintenancePriority.Medium;
        public MaintenanceStatus MaintenanceStatus { get; set; } = MaintenanceStatus.Reported;

        public DateTime? ScheduleDate { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public decimal? RepairCost { get; set; }
        public string? TechnicianNotes { get; set; } = string.Empty;

        public List<Image> Images { get; set; } = new();

    }
}
