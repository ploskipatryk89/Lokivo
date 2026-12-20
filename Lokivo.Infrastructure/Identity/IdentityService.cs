using Lokivo.Application.Abstractions;
using Lokivo.Application.Common;
using Lokivo.Application.Features.Users.Dtos;
using Lokivo.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

using Lokivo.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Lokivo.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private readonly LokivoDbContext _db;

    public IdentityService(
        LokivoDbContext db,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _userManager = userManager;
        _signInManager = signInManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task InitializeOrganizationAsync(Guid userId, Guid organizationId, CancellationToken ct)
    {
        var user = await _db.Users.SingleAsync(u => u.Id == userId && u.OrganizationId == null, ct);
        user.OrganizationId = organizationId;
        var roleId = await _db.Roles.Where(r => r.Name == SystemRoles.OrganizationAdmin)
            .Select(r => r.Id).SingleAsync(ct);
        _db.UserRoles.Add(new IdentityUserRole<Guid> { UserId = userId, RoleId = roleId });
    }
    public async Task<CurrentUserOrganizationDto?> GetOrganizationAsync(Guid userId, CancellationToken ct)
    {
        return await (from u in _db.Users
            join link in _db.UserRoles on u.Id equals link.UserId
            join r in _db.Roles on link.RoleId equals r.Id
            join o in _db.Organizations on u.OrganizationId equals o.Id
            where u.Id == userId && o.IsActive
            select new CurrentUserOrganizationDto(o.Id,
                o.OrganizationType == OrganizationType.Private ? "Moja przestrzeń" :
                    _db.Companies.Where(c => c.OrganizationId == o.Id).Select(c => c.LegalName).FirstOrDefault() ?? "Firma",
                o.OrganizationType, o.ManagementModel, r.Name!)).SingleOrDefaultAsync(ct);
    }

    public async Task<IdentityOperationResult> CreateUserAsync(
        string email,
        string password)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new ConflictException(
                $"Użytkownik o adresie e-mail {email} już istnieje.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return new IdentityOperationResult(
                false,
                result.Errors.Select(error => error.Description).ToList(),
                null);
        }

        return new IdentityOperationResult(true, new List<string>(), user.Id);
    }

    public async Task<IdentityOperationResult> LoginAsync(
        string email,
        string password)
    {
        const string errorMessage =
            "Nieprawidłowy adres e-mail lub hasło albo konto jest niedostępne.";

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return new IdentityOperationResult(
                false, new List<string> { errorMessage }, null);
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return new IdentityOperationResult(
                false, new List<string> { errorMessage }, null);
        }

        return new IdentityOperationResult(true, new List<string>(), user.Id);
    }

    public async Task<IList<string>> GetUserRolesAsync(Guid userId)
    {
        var user = await FindRequiredUserAsync(userId);
        return (await _userManager.GetRolesAsync(user)).ToList();
    }

    public async Task<IdentityUserDto> GetUserAsync(Guid userId)
    {
        var user = await FindRequiredUserAsync(userId);
        return await BuildUserDtoAsync(user);
    }

    public async Task<IdentityUserDto> GetCurrentUserAsync()
    {
        var principal = _httpContextAccessor.HttpContext?.User;

        if (principal?.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException("Użytkownik nie jest zalogowany.");
        }

        var user = await _userManager.GetUserAsync(principal)
            ?? throw new UnauthorizedAccessException(
                "Nie znaleziono zalogowanego użytkownika.");

        return await BuildUserDtoAsync(user);
    }

    private async Task<ApplicationUser> FindRequiredUserAsync(Guid userId)
    {
        return await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new KeyNotFoundException("Nie znaleziono użytkownika.");
    }

    private async Task<IdentityUserDto> BuildUserDtoAsync(ApplicationUser user)
    {
        var email = user.Email
            ?? throw new InvalidOperationException("Konto nie ma adresu e-mail.");

        var roles = await _userManager.GetRolesAsync(user);

        return new IdentityUserDto(user.Id, email, roles.ToList());
    }
}


