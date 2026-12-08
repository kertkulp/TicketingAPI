using Ticketing.Api.Domain;

public record RegisterRequest(string Email, string Password, UserRole Role);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, DateTimeOffset ExpiresAt);
