using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using VEOPACE.Domain.Entities;
using VEOPACE.Infrastructure.Persistence;

namespace VEOPACE.Api.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string TestKeyId = "VEOPACE-test-key";
    private const string TestIssuer = "VEOPACE";
    private const string TestAudience = "VEOPACE";

    private const string TestJwtSecret =
        "VEOPACE-Test-Only-Secret-Key-2026-At-Least-32-Characters";

    private SqliteConnection? _connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["JwtSettings:Secret"] = TestJwtSecret,
                    ["JwtSettings:Issuer"] = TestIssuer,
                    ["JwtSettings:Audience"] = TestAudience
                });
        });

        builder.ConfigureLogging(logging =>
        {
            logging.AddFilter(
                "Microsoft.AspNetCore.Authentication",
                LogLevel.Debug);
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<VEOPACEDbContext>>();
            services.RemoveAll<VEOPACEDbContext>();

            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            services.AddDbContext<VEOPACEDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.PostConfigure<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme,
                options =>
                {
                    var validationKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(TestJwtSecret))
                    {
                        KeyId = TestKeyId
                    };

                    options.TokenValidationParameters.IssuerSigningKey =
                        validationKey;

                    options.TokenValidationParameters.IssuerSigningKeys =
                        new[] { validationKey };

                    options.TokenValidationParameters.IssuerSigningKeyResolver =
                        (token, securityToken, kid, validationParameters) =>
                            kid == TestKeyId
                                ? new SecurityKey[] { validationKey }
                                : Array.Empty<SecurityKey>();
                });
        });
    }

    public HttpClient CreateAuthenticatedClient(Guid userId)
    {
        var client = CreateClient();

        using var scope = Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<VEOPACEDbContext>();

        var userExists = context.Users
            .Any(user => user.Id == userId);

        if (!userExists)
        {
            var user = new User(
                "Usuário de Teste",
                $"{userId:N}@VEOPACE.test",
                "test-password-hash");

            context.Entry(user)
                .Property(user => user.Id)
                .CurrentValue = userId;

            context.Users.Add(user);
            context.SaveChanges();
        }

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", GenerateToken(userId));

        return client;
    }

    private string GenerateToken(Guid userId)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(TestJwtSecret))
        {
            KeyId = TestKeyId
        };

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = TestIssuer,
            Audience = TestAudience,
            Subject = new ClaimsIdentity(
            [
                new Claim(
                    ClaimTypes.NameIdentifier,
                    userId.ToString())
            ]),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256Signature)
        };

        var handler = new JwtSecurityTokenHandler();

        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection?.Dispose();
        }
    }
}