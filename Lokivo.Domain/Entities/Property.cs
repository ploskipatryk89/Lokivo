using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Property : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; }

        public Guid? PropertyOwnerId { get; set; }
        public PropertyOwner? PropertyOwner { get; set; }

        public Guid AddressId { get; set; }
        public Address Address { get; set; }
        public string InternalName { get; set; } = string.Empty;
        public PropertyType PropertyType { get; set; }
        public decimal AreaM2 { get; set; }
        public int? Floor { get; set; }
        public int? TotalFloorsInBuilding { get; set; }

        public string? Description { get; set; } = string.Empty;
        public PropertyStatus PropertyStatus { get; set; }
        public bool HasElevator { get; set; }
        public string? LandAndMortgageRegisterNumber { get; set; } = string.Empty;

        public List<Equipment> Equipments { get; set; } = new();
        public List<Room> Rooms { get; set; } = new();

        public List<Lease> Leases { get; set; }

        public List<Image> Images { get; set; } = new();
        public List<MaintenanceRequest> MaintenanceRequests { get; set; } = new();

        public List<UtilityMeter> UtilityMeters { get; set; } = new();

    }
}
