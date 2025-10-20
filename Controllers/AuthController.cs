using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeScribe.Api.Models;
using SafeScribe.Api.Repositories;
using SafeScribe.Api.Services;

namespace SafeScribe.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IUserRepository users, ITokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    [Authorize(Roles = "Admin")] // apenas Admin pode criar usuários
    public ActionResult<AuthResponse> Register(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Username e Password são obrigatórios.");

        var existing = users.GetByUsername(req.Username);
        if (existing is not null) return Conflict("Usuário já existe.");

        var user = new User
        {
            Username = req.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = string.IsNullOrWhiteSpace(req.Role) ? "Viewer" : req.Role
        };

        users.Add(user);

        var (token, exp) = tokens.GenerateAccessToken(user);
        return Ok(new AuthResponse(token, exp, user.Username, user.Role));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<AuthResponse> Login(LoginRequest req)
    {
        var user = users.GetByUsername(req.Username);
        if (user is null) return Unauthorized("Credenciais inválidas.");

        var ok = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
        if (!ok) return Unauthorized("Credenciais inválidas.");

        var (token, exp) = tokens.GenerateAccessToken(user);
        return Ok(new AuthResponse(token, exp, user.Username, user.Role));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<object> Me() =>
        Ok(new
        {
            User = User.Identity?.Name,
            Role = User.Claims.FirstOrDefault(c => c.Type.Contains("role"))?.Value
        });
}
