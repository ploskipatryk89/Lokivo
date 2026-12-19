using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Lease : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; }

        public Guid PropertyId { get; set; } 
        public Property Property { get; set; }
        public string ContractNumber { get; set; } = string.Empty;


        public LeaseStatus LeaseStatus { get; set; }
        
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public DateOnly? TerminationDate { get; set; }

        public decimal RentAmount { get; set; }
        public decimal AdminFeeAmount { get; set; }
        public decimal UtilitiesAdvanceAmount { get; set; }
        public int PaymentDayOfMonth { get; set; } = 10;

        public decimal DepositAmount { get; set; }
        public bool IsDepositPaid { get; set; }
        public DateOnly? DepositPaidDate { get; set; }


        public string? Notes { get; set; }
        public List<LeaseTenant> LeaseTenants { get; set; } = new();

    }
}
