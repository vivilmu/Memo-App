using MemoApp.Application.Response;

public interface IMemoService
{
    Task<GeneralResponses> CreateNewMemo (MemoRequest request);
    Task<GeneralResponses> UpdateMemo (MemoUpdateRequest request);
    Task<GeneralResponses> DeleteMemoAsync (DeleteMemoRequest request);
}