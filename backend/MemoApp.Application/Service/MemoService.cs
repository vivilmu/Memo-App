using MemoApp.Application.Response;
using MemoApp.Domain.Entity;

public class MemoService : IMemoService
{
    private readonly IMemoRepository _memo;

    public MemoService (IMemoRepository memo)
    {
        memo = _memo;
    }

    public async Task<GeneralResponses> CreateNewMemo (MemoRequest request)
    {
        var existingMemo =  await _memo.SearchMemo(request.Id);

        if(existingMemo != null)
        {
            
        }
         return new GeneralResponses
            {
                Status = true,
                Message = "User Successfully created.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Title}
                }
            };
    }


}