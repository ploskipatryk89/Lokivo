using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class UtilityMeter : BaseEntity
    {
        public Guid PropertyId { get; set; }
        public Property Property { get; set;}
        public string? SerialNumber { get; set; } = string.Empty;

        public MeterType MeterType { get; set; }
        public MeterUnit? MeterUnit { get; set; }
        public string? Location { get; set; }
        public List<MeterReading> Readings { get; set; } = new();
    }
}
