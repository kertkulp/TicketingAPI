using Ticketing.Api.Domain;

namespace Ticketing.Api.Features.Auth;

public record RegisterRequest(string Email, string Password);

public record RegisterResponse(Guid Id, string Email, UserRole Role);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, DateTimeOffset ExpiresAt);
