namespace Lokivo.Application.Abstractions;

public record IdentityUserDto(
    Guid Id,
    string Email,
    IReadOnlyList<string> SystemRoles);