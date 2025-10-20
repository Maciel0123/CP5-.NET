using BCrypt.Net;
using SafeScribe.Api.Models;

namespace SafeScribe.Api.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new()
    {
        // Usuário ADM inicial para testes
        new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = "Admin"
        },
        new User
        {
            Username = "editor",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Editor@123"),
            Role = "Editor"
        },
        new User
        {
            Username = "viewer",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Viewer@123"),
            Role = "Viewer"
        }
    };

    public User? GetByUsername(string username) =>
        _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public void Add(User user) => _users.Add(user);

    public IEnumerable<User> GetAll() => _users.AsReadOnly();
}
