using System.ComponentModel.DataAnnotations;
using MemoApp.Application.Response;
using MemoApp.Domain.Entity;
public class UserService : IUserService
{
    // public UserService (IServiceCollection memoAppDbContext)
    // {
        
    // }
    private readonly IUserRepository _collection;

    public UserService (IUserRepository collection)
    {
        _collection = collection;
    }

    public async Task<GeneralResponses> CreateUserAsync(CreateUsers request)
    {
        var existingUser = await _collection.searchUsers(request.Username);

        if (request != null)
        {
            if(existingUser != null)
            {
                return new GeneralResponses
                {
                    Status = true,
                    Message = "Username Telah Terdaftar.",
                    Data = new Dictionary<string, string>
                    {
                        { "Username", request?.Username }
                    }
                };
            }
            else
            {
                var user = new User
                {
                    Username = request.Username,
                    Name = request.Name,
                    Password = request.Password,
                    UserRole = request.UserRole,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow

                };
                await _collection.AddUsers(user);
            }
        }

        return new GeneralResponses
            {
                Status = true,
                Message = "User Successfully created.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Username }
                }
            };
    }

    public async Task<GeneralResponses> UpdateUserAsync (UpdateUsers request)
    {
        var existingUser = await _collection.searchUsers(request.Username);

        if (existingUser != null)
        {
                existingUser.Name = request?.Name ?? existingUser.Name;
                existingUser.Password = request?.Password ?? existingUser.Password;
                existingUser.UserRole = request?.UserRole ?? existingUser.UserRole;
                existingUser.UpdatedAt = DateTime.UtcNow;
            await _collection.UpdateUsers(existingUser);
        }
        else
        {
            return new GeneralResponses
            {
                Status = true,
                    Message = "User Is Not Found.",
                    Data = new Dictionary<string, string>
                    {
                        { "Username", request?.Username }
                    }
            };
        }
        
        return new GeneralResponses
        {
             Status = true,
                Message = "User Updated Successfully.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Username }
                }
        };
    }

    public async Task<GeneralResponses> DeleteUserAsync (DeleteUsers request)
    {
        var existingUser = await _collection.searchUsers(request.Username);
        if (existingUser != null)
        {
            await _collection.DeleteUsers(existingUser);
        
            return new GeneralResponses
            {
                Status = true,
                    Message = "User Deleted.",
                    Data = new Dictionary<string, string>
                    {
                        { "Username", request?.Username }
                    }
            };
        } else
        {
            return new GeneralResponses
            {
                Status = true,
                    Message = "User Not Found.",
                    Data = new Dictionary<string, string>
                    {
                        { "Username", request?.Username }
                    }
            };
        }

        
    }
}