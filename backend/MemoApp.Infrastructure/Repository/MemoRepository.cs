using MemoApp.Domain.Entity;
using MemoApp.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;

public class MemoRepository : IMemoRepository
{
    private readonly MemoAppDbContext _memo;

    public MemoRepository (MemoAppDbContext memo)
    {
        _memo = memo;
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

    // public async Task RandomNum (MemoList memo)
    // {
    //     var SeqNum =  _memo.MemoList.MaxAsync(x => x.Seq == memo.Seq);

    //     memo.Seq += 1;

    //     await _memo.MemoList.AddAsync(memo);
    // }

    public async Task<List<MemoList>> ListSeq(int seq)
    {
        return await _memo.MemoList.Where(x => x.Seq > seq).ToListAsync();
    }
    public async Task<MemoList> SearchSeq (int Seq)
    {
        return _memo.MemoList.FirstOrDefault(x => x.Seq == Seq);
    }

    public async Task<int> MaxSeq ()
    {
        var MaxSeq = await _memo.MemoList.MaxAsync(x => (int?)x.Seq) ?? 0;
        return MaxSeq;
    }

    public async Task UpdateMemo (MemoList memo)
    {
        _memo.MemoList.Update(memo);
        await _memo.SaveChangesAsync();
    }

    public async Task DeleteMemo (MemoList memo)
    {
        _memo.MemoList.Remove(memo);
        await _memo.SaveChangesAsync();
    }
}