using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Entities
{
    public class Organization : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public OrganizationType OrganizationType { get; set; }
        public ManagementModel ManagementModel { get; set; }


        //Dane jesli firma
        public string? TaxNumber
        {
            get => field;

            set
            {
                if (value is not null && (value.Length != 10 || !value.All(char.IsAsciiDigit)))
                {
                    throw new ArgumentException("Nip musi zaiwerac dokladnie 10 cyfr");
                }

                field = value;
            }
        }
    }
}
