using Lokivo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Enums
{
    public enum PaymentStatus
    {
        Pending = 1, 
        Paid = 2,
        PartiallyPaid = 3,
        Overdue = 4,
        Cancelled = 5

    }
}
