using Lokivo.Application;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Lokivo.Api.Controllers;
using Lokivo.Domain.Entities;
using Lokivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Lokivo.Infrastructure.Identity;
using System.Security.Claims;

var services = new ServiceCollection();
services.AddLogging();
services.AddAuthentication();
services.AddHttpContextAccessor();
services.AddDbContext<LokivoDbContext>(o => o.UseSqlServer(@"Server=localhost\SQLEXPRESS;Database=Lokivo.Db;Integrated Security=true;TrustServerCertificate=true"));
services.AddIdentityConfiguration();
services.AddScoped<IIdentityService,IdentityService>();
using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();
var sp = scope.ServiceProvider;
var db = sp.GetRequiredService<LokivoDbContext>();
var identity = sp.GetRequiredService<IIdentityService>();
await using var tx = await db.Database.BeginTransactionAsync();
if ((await db.Database.GetPendingMigrationsAsync()).Any()) {
    var assembly = db.GetService<IMigrationsAssembly>();
    var migration = assembly.CreateMigration(assembly.Migrations.Single(m=>m.Key.EndsWith("_FixedIdentityRoles")).Value,db.Database.ProviderName);
    foreach(var command in db.GetService<IMigrationsSqlGenerator>().Generate(migration.UpOperations, db.Model))
        await db.Database.ExecuteSqlRawAsync(command.CommandText);
}
var ct = CancellationToken.None;
var accounts = await db.Users.Where(u=>u.OrganizationId!=null).Select(u=>u.Id).ToListAsync();
foreach (var id0 in accounts) if(await identity.GetOrganizationAsync(id0,ct)==null) throw new Exception();
if (await db.Roles.CountAsync()!=6 || await db.UserRoles.CountAsync()!=await db.Users.CountAsync()) throw new Exception();
Console.WriteLine($"Accounts linked: {accounts.Count}, roles: {await db.Roles.CountAsync()}, claims: {await db.RoleClaims.CountAsync()}");
var org = new Organization { OrganizationType = OrganizationType.Company, ManagementModel = ManagementModel.Mixed };
async Task<Guid> Account(){
    var result = await identity.CreateUserAsync($"{Guid.NewGuid()}@example.test",$"Aa!9{Guid.NewGuid()}");
    return result.UserId.Value;
}
var admin = await Account();
var worker = await Account();
db.Organizations.Add(org);
await identity.InitializeOrganizationAsync(admin,org.Id,ct);
await db.SaveChangesAsync();
var employee = await db.Roles.SingleAsync(r=>r.Name=="Employee");
(await db.Users.FindAsync(worker)).OrganizationId=org.Id;
db.UserRoles.Add(new(){UserId=worker,RoleId=employee.Id});
await db.SaveChangesAsync();
var jwt=new Lokivo.Infrastructure.Authentication.JwtTokenService(
    Microsoft.Extensions.Options.Options.Create(new Lokivo.Infrastructure.Configuration.JwtOptions{
        Issuer="test",Audience="test",ExpiryInMinutes=5,Secret=Guid.NewGuid().ToString("N")}),
    sp.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>());
foreach(var (id,role) in new[]{(worker,"Employee"),(admin,"OrganizationAdmin")}) {
    var token=await jwt.GenerateTokenAsync(id);
    var claims=new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(token).Claims;
    if(claims.Single(c=>c.Type==ClaimTypes.Role).Value!=role) throw new Exception();
}
await tx.RollbackAsync();
Console.WriteLine("PASS");
