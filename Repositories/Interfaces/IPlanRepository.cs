using GYMSystem_Part06.Entites;

namespace GYMSystem_Part06.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
