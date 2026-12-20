using Lokivo.Application.Features.Properties.Dtos;

namespace Lokivo.Application.Features.PropertyOwners.Dtos
{
    public record PropertyOwnerDetailsDto(
        string FirstName,
        string LastName,
        string ContactEmail,
        string? PhoneNumber,
        bool HasAccount,
        List<PropertyListDto> Properties
    );
}
