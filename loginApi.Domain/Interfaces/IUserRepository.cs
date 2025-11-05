using loginApi.Domain.Models;

namespace loginApi.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByUsername(string username);
}