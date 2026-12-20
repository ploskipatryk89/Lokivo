
namespace Lokivo.Application.Features.PropertyOwners.Dtos
{
    public record PropertyOwnerListDto(

        Guid Id,
        string FirstName,
        string LastName,
        string ContactEmail,
        string? PhoneNumber,
        int? PropertiesCount,
        bool HasAccount
        );
    

    
    
        

    
}
