using MemoApp.Application.Response;
using Microsoft.AspNetCore.Mvc;

public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController (IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("create-user")]
    public async Task<GeneralResponses> CreateUser ([FromBody] CreateUsers request)
    {
        var result = await _userService.CreateUserAsync(request);
        return result;
    }

    [HttpPost("update-user")]
    public async Task<GeneralResponses> UpdateUser ([FromBody] UpdateUsers request)
    {
        var result = await _userService.UpdateUserAsync(request);
        return result;
    }

    [HttpPost("delete-user")]
    public async Task<GeneralResponses> DeleteUsers ([FromBody] DeleteUsers request)
    {
        var result = await _userService.DeleteUserAsync(request);
        return result;
    }
}