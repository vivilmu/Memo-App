

using MemoApp.Domain.Entity;
using MemoApp.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly MemoAppDbContext _memo;

    public UserRepository (MemoAppDbContext memoContext)
    {
        _memo = memoContext;
    }

    public async Task AddUsers (User user)
    {
        _memo.User.Add(user);
        await _memo.SaveChangesAsync();
    }

    public async Task UpdateUsers (User user)
    {
        _memo.User.Update(user);
        await _memo.SaveChangesAsync();
    }

    public async Task<User> searchUsers (string username)
    {
        return await _memo.User.FirstOrDefaultAsync(x => x.Username == username);
    }

    public async Task DeleteUsers (User user)
    {
        _memo.User.Remove(user);
        await _memo.SaveChangesAsync();
    }

}