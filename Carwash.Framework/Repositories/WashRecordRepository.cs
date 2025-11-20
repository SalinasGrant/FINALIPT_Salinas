using Carwash.Domain;
using Microsoft.EntityFrameworkCore;

namespace Carwash.Framework.Repositories;

public sealed class WashRecordRepository : IWashRecordRepository
{
    private readonly CarwashDbContext _db;

    public WashRecordRepository(CarwashDbContext db) => _db = db;

    public Task<List<WashRecord>> GetAllAsync(CancellationToken ct = default) =>
        _db.WashRecords.AsNoTracking().OrderByDescending(x => x.WashedAt).ToListAsync(ct);

    public Task<WashRecord?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.WashRecords.FindAsync(new object[] { id }, ct).AsTask();

    public Task UpdateAsync(WashRecord entity, CancellationToken ct = default)
    {
        _db.WashRecords.Update(entity);
        return Task.CompletedTask;
    }

    public async Task AddAsync(WashRecord entity, CancellationToken ct = default) =>
        await _db.WashRecords.AddAsync(entity, ct);

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.WashRecords.FindAsync(new object[] { id }, ct);
        if (entity is not null) _db.WashRecords.Remove(entity);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}