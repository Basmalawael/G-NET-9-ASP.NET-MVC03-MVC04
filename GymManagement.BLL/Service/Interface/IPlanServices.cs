using GymManagement.BLL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Interface
{
    public interface IPlanServices
    {
        // Get Plan To Update
        Task<PlanToUpdateViewModel> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);

        Task<bool> UpdatePlanAysnc(int id, PlanToUpdateViewModel model, CancellationToken ct = default);

        Task<string> TogglePlanStatusAsync(int id, CancellationToken ct = default);

    }
}
