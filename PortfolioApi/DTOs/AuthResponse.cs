namespace PortfolioApi.DTOs;

public sealed record AuthResponse(
    string Email,
    IReadOnlyList<string> Roles
);
