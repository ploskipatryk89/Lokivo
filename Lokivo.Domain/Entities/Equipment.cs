using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Equipment : BaseEntity
    {
        public Guid PropertyId { get; set; }
        public Property Property { get; set; }

        public Guid? RoomId { get; set; }
        public Room? Room { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Brand { get; set; } = string.Empty;
        public string? Model { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public int Quantity { get; set; } = 1;
        public EquipmentCondition Condition { get; set; }
        public decimal? EstimatedValue { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public DateOnly? WarrantyExpirationDate { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public List<Image> Images { get; set; } = new();
    }
}
