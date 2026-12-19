using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Employee : Person
    {
        public string EmployeeNumber { get; set; } = string.Empty;
        public Guid CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public string? Position { get; set; }

        public DateOnly? EmploymentStartDate { get; set; }
        public DateOnly? EmploymentEndDate { get; set; }
    }
}
