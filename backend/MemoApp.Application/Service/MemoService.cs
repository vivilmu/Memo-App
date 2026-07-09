using MemoApp.Application.Response;
using MemoApp.Domain.Entity;

public class MemoService : IMemoService
{
    private readonly IMemoRepository _memo;

    public MemoService (IMemoRepository memo)
    {
        _memo = memo;
    }

    public async Task<GeneralResponses> CreateNewMemo (MemoRequest request)
    {
        var maxNum = await _memo.MaxSeq();
        var memo = new MemoList
        {

            Seq = maxNum +1,
            UserId = request.UserId,
            Title = request.Title,
            Type = request.Type,
            Status = request.Status,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        }; 
        await _memo.AddNewMemo(memo);
        
         return new GeneralResponses
            {
                Status = true,
                Message = "Memo Successfully created.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Title}
                }
            };
    }
    public async Task<GeneralResponses> UpdateMemo (MemoUpdateRequest request)
    {
        var existingMemo =  await _memo.SearchMemo(request.Id);

        if(existingMemo != null)
        {
            existingMemo.Seq = request?.Seq ?? existingMemo.Seq;
            existingMemo.Title = request?.Title ?? existingMemo.Title;
            existingMemo.Type = request?.Type ?? existingMemo.Type;
            existingMemo.Status = request?.Status ?? existingMemo.Status;
            existingMemo.StartDate = request?.StartDate ?? existingMemo.StartDate;
            existingMemo.DueDate = request?.DueDate ?? existingMemo.DueDate;
            existingMemo.UpdatedAt = DateTime.UtcNow;
            await _memo.UpdateMemo(existingMemo);
        } else
        {
            return new GeneralResponses
            {
                Status = true,
                Message = "Failed to Update the Memo.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Title}
                }
            };
        }

         return new GeneralResponses
            {
                Status = true,
                Message = "User Successfully Updated.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Title}
                }
            };
    }

    public async Task<GeneralResponses> DeleteMemoAsync (DeleteMemoRequest request)
    {
        var existingMemo =  await _memo.SearchMemo(request.Id);
        var existingSeq = await _memo.SearchSeq(request.Seq);
        // var maxNum = await _memo.MaxSeq();
        var hapus = await _memo.ListSeq(request.Seq);
        // var items = 0;
        // var bro = 0;
        if (existingMemo != null && existingSeq != null)
        {
            await _memo.DeleteMemo(existingMemo);
            for(int i = 0 ; i < hapus.Count ; i++ )
            {
                hapus[i].Seq = hapus[i].Seq - 1;
                await _memo.UpdateMemo(hapus[i]);
            }
        }
        else
        {
            return new GeneralResponses
            {
                Status = true,
                Message = "Failed to Delete the Memo.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Title }
                }
            };
        }

        return new GeneralResponses
            {
                Status = true,
                Message = "Memo Deleted Succesfully.",
                Data = new Dictionary<string, string>
                {
                    { "Username", request?.Title }
                }
            };
    }

}