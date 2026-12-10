using Assignment_MVC_2.Entity;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface IplanRepository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan?> PlanAsync(int id,CancellationToken ct =default);
       Task<int> UpdateAsync(CancellationToken ct=default);
    }
}
