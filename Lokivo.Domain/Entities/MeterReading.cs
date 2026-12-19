using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class MeterReading : BaseEntity
    {
        public Guid UtilityMeterId { get; set; }
        public UtilityMeter UtilityMeter { get; set; }
        public decimal Value { get; set; }
        public DateOnly ReadingDate { get; set; }
        public ReadingType ReadingType { get; set; }
        public Guid? ImageId { get; set; }
        public Image? Image { get; set; } = null!;
    }
}
