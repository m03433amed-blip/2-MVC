using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Plan;

namespace Gym_Project.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository PlanRepo;
        private readonly IMembershipRepository MembershipRepo;

        public PlanService(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            PlanRepo = planRepo;
            MembershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var Plans = await PlanRepo.GetAllAsync();

            // cast Plan to Plan View Model 
            var PlanVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.ID,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActivity
            });
            return PlanVM;

        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActivity) return null; 
            var HasMemberships = await MembershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
            };

            return PlanVM;

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;

            var HasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (HasMembership) return false;

            plan.IsActivity = !plan.IsActivity;
            plan.UodatedAt = DateTime.Now;

          return await PlanRepo.UpdateAsync(ct) > 0 ;

        }

        public async Task<bool> updatePlanAsync(int id, EditPlanViewModel PlanVm, CancellationToken ct = default)
        {
            var planDb = await PlanRepo.GetByIdAsync(id);

            if (planDb is null || !planDb.IsActivity) return false;
            

            var HasMemberships = await MembershipRepo
               .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            planDb.Price = PlanVm.Price;
            planDb.Description = PlanVm.Description;
            planDb.DurationDays = PlanVm.DurationDays;
            planDb.UodatedAt = DateTime.Now;


            var result = await PlanRepo.UpdateAsync(ct);

            if (result > 0) return true; 
            return false;
        }
    }
}
