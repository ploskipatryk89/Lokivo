using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; }
        public Guid LeaseId { get; set; }
        public Lease Lease { get; set; }
        public string Title { get; set; } = string.Empty;

        public PaymentCategory PaymentCategory { get; set; } = PaymentCategory.MonthlyRent;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? PaidDate { get; set; }

        public int BillingMonth { get; set; }
        public int BillingYear { get; set; }
        public string? Notes { get; set; }
    }
}
