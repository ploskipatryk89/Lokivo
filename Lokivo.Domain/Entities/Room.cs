using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Room : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid PropertyId { get; set; }
        public Property Property { get; set; }

        public RoomType RoomType { get; set; }
        public decimal AreaM2 { get; set; }
        public List<Equipment> Equipments { get; set; } = new();
    }
}
