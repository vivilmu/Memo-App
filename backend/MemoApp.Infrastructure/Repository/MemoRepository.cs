using MemoApp.Domain.Entity;
using MemoApp.Infrastructure.Model;

public class MemoRepository : IMemoRepository
{
    private readonly MemoAppDbContext _memo;

    public MemoRepository (MemoAppDbContext memo)
    {
        memo = _memo;
    }

    public async Task AddNewMemo (MemoList memo)
    {
        _memo.MemoList.Add(memo);
        await _memo.SaveChangesAsync();
    }

    public async Task<MemoList> SearchMemo (int Id)
    {
        return _memo.MemoList.FirstOrDefault(x => x.Id == Id);
    }

    public async Task UpdateMemo (MemoList memo)
    {
        _memo.MemoList.Update(memo);
        await _memo.SaveChangesAsync();
    }

}