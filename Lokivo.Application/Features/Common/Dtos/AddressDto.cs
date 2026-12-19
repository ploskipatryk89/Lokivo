using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Common.Dtos
{
    public record AddressDto
    {
        public string Land { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;

        public string PostalCode { get; init;  } = string.Empty;

        public string Street { get; set; } = string.Empty;

        public string HouseNumber { get; set; } = string.Empty;

        public string? FlatNumber { get; init; }
    }
}
