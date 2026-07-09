using MemoApp.Domain.Entity;

public interface IMemoRepository
{
    Task AddNewMemo (MemoList memo);
    Task<MemoList> SearchMemo (int Id);
    Task UpdateMemo (MemoList memo);
    Task DeleteMemo (MemoList memo);
    Task<MemoList> SearchSeq (int seq);
    // Task RandomNum (MemoList memo);
    Task<int> MaxSeq ();
    Task<List<MemoList>> ListSeq(int seq);
}