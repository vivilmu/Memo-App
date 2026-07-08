using MemoApp.Domain.Entity;

public interface IUserRepository
{
    Task AddUsers(User user);
    Task UpdateUsers(User user);
    Task DeleteUsers(User user);
    Task<User> searchUsers(string username);
}