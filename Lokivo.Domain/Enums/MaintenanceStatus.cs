using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Enums
{
    public enum MaintenanceStatus
    {
        Reported = 1,
        Assigned = 2,
        InProgress = 3,
        Resolved = 4,
        Cancelled = 5
    }
}
