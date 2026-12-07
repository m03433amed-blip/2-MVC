using Gym_Project.ViewModel.Plan;

namespace Gym_Project.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default);

        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> updatePlanAsync(int id, EditPlanViewModel PlanVm, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
