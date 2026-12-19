using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Company : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string LegalName { get; set; } = string.Empty;

        public string TaxNumber
        {
            get => field;
            set
            {
                if (value is null || value.Length != 10 || !value.All(char.IsAsciiDigit))
                {
                    throw new ArgumentException("NIP musi zawierać dokładnie 10 cyfr.", nameof(TaxNumber));
                }

                field = value;
            }
        }

        public Address? RegisteredAddress { get; set; }
        public ICollection<Employee> Employees { get; } = new List<Employee>();
    }
}
