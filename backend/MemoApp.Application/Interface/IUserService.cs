

using MemoApp.Application.Response;

public interface IUserService
{
    Task<GeneralResponses> CreateUserAsync(CreateUsers request);
    Task<GeneralResponses> UpdateUserAsync(UpdateUsers request);
    Task<GeneralResponses> DeleteUserAsync(DeleteUsers request);
}