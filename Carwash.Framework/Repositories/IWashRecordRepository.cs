using Carwash.Domain;

namespace Carwash.Framework.Repositories;

public interface IWashRecordRepository
{
    Task<List<WashRecord>> GetAllAsync(CancellationToken ct = default);
    Task<WashRecord?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(WashRecord entity, CancellationToken ct = default);
    Task UpdateAsync(WashRecord entity, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}