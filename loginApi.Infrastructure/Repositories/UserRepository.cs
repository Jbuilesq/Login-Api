using loginApi.Domain.Interfaces;
using loginApi.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace loginApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    public readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<User?> GetUserByUsername(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }
}