using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ticketing.Api.Data;
using Ticketing.Api.Domain;

namespace Ticketing.Api.Features.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group
            .MapPost("/register", Register)
            .Produces<RegisterResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(409)
            .WithName("Register");

        group
            .MapPost("/login", Login)
            .Produces<AuthResponse>()
            .ProducesProblem(401)
            .WithName("Login");
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        IPasswordHasher<User> hasher,
        AppDbContext db,
        CancellationToken ct
    )
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Email))
            errors["Email"] = ["Email is required"];
        else if (!request.Email.Contains('@'))
            errors["Email"] = ["Email format is incorrect"];

        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 8)
            errors["Password"] = ["Password must be at least 8 characters"];

        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var emailNormalized = request.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(u => u.Email == emailNormalized, ct))
            return Results.Problem(
                title: "Email found",
                detail: "This email has already been registered",
                statusCode: StatusCodes.Status409Conflict
            );

        var user = new User
        {
            Email = emailNormalized,
            PasswordHash = string.Empty,
            Role = UserRole.Customer,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return Results.Problem(
                title: "Email found",
                detail: "This email has already been registered",
                statusCode: StatusCodes.Status409Conflict
            );
        }

        return Results.Ok(new RegisterResponse(user.Id, user.Email, user.Role));
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        IPasswordHasher<User> hasher,
        ITokenService token,
        AppDbContext db,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            return Results.Unauthorized();

        var email = request.Email.Trim().ToLowerInvariant();

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null)
            return Results.Unauthorized();

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
            return Results.Unauthorized();

        return Results.Ok(token.CreateToken(user));
    }
}
