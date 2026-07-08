using MemoApp.Domain.Entity;

public interface IMemoRepository
{
    Task AddNewMemo (MemoList memo);
    Task<MemoList> SearchMemo (int Id);
    Task UpdateMemo (MemoList memo);
}