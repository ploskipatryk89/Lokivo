namespace Lokivo.Application.Features.Properties.Dtos
{
    public record PropertyListDto(
        Guid Id,
        string PropertyOwnerName,
        string Adres,
        decimal Area,
        int RoomCount,
        string PropertyType,
        string Status,
        int? Floor
    );
}
