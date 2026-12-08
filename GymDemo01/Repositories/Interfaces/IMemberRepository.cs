using GymDemo01.Entities;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface IMemberRepository 
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
