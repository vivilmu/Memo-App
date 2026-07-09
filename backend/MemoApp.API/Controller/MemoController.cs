using MemoApp.Application.Response;
using Microsoft.AspNetCore.Mvc;

public class MemoController : ControllerBase
{
    private readonly IMemoService _memo;

    public MemoController (IMemoService memo)
    {
        _memo = memo;
    }

    [HttpPost("create-memo")]
    public async Task<GeneralResponses> CreateMemo ([FromBody]MemoRequest request)
    {
        var result = await _memo.CreateNewMemo(request);
        return result;
    }

    [HttpPost("update-memo")]
    public async Task<GeneralResponses> UpdateMemo ([FromBody]MemoUpdateRequest request)
    {
        var result = await _memo.UpdateMemo(request);
        return result;
    }

    [HttpPost("delete-memo")]
    public async Task<GeneralResponses> DeleteMemo ([FromBody]DeleteMemoRequest request)
    {
        var result = await _memo.DeleteMemoAsync(request);
        return result;
    }
}