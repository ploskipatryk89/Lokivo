using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Image : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public bool IsMain { get; set; }


        public Guid? PropertyId { get; set; }
        public Property? Property { get; set; }

        public Guid? EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }

        public Guid? MaintenanceRequestId { get; set; }
        public MaintenanceRequest? MaintenanceRequest { get; set; }
    }
}
