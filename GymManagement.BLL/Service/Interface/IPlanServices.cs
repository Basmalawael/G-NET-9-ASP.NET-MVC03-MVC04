using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Interface
{
    public interface IPlanServices
    {
        Task<Result<IEnumerable<PlanViewModel>>> GetAllPlanAsync(CancellationToken ct = default);
        Task<Result<PlanViewModel>> GetByIdAsync(int planId, CancellationToken ct = default);

        // Get Plan To Update
        Task<Result<PlanToUpdateViewModel>> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);

        Task<Result> UpdatePlanAysnc(int id, PlanToUpdateViewModel model, CancellationToken ct = default);

        Task<Result> TogglePlanStatusAsync(int id, CancellationToken ct = default);

    }
}
