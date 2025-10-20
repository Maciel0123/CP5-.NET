using SafeScribe.Api.Models;

namespace SafeScribe.Api.Repositories;

public interface IUserRepository
{
    User? GetByUsername(string username);
    void Add(User user);
    IEnumerable<User> GetAll();
}
