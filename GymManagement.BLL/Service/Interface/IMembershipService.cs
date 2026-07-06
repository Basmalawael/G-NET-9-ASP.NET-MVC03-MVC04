using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Interface
{
    public interface IMembershipService
    {
        //Get All MemberShip :
        IEnumerable<MemberShipViewModel> GetAllMemberShips();

        //CreateMemberShip : 
        Task<Result> CreateMemberShipAsync(CreateMemberShipViewModel memberShip, CancellationToken ct = default);

        Task<IEnumerable<MemberSelectViewModel>> GetMemberDropDown(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectViewModel>> GetPlanDropDown(CancellationToken ct = default);

        // Cancel
        Task<Result> CancelMemberShipAsync(int membershipId);

    }
}
