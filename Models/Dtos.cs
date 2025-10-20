namespace SafeScribe.Api.Models;

public record RegisterRequest(string Username, string Password, string Role);
public record LoginRequest(string Username, string Password);
public record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, string Username, string Role);
public record NoteDto(Guid Id, string Title, string Content);
