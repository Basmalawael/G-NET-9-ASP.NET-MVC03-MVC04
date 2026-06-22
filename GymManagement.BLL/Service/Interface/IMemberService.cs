using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Interface
{
    public interface IMemberService
    {
        //Get All :
        Task<IEnumerable<MemberViewModel>>GetAllAsync(CancellationToken ct = default);  
        
        //Create Member :           اللي فيه ال Validation 
        Task<Result>CreateMemberAsync(CreateMemberViewModel member , CancellationToken ct  = default );

        //Get Member Details :
        Task<MemberViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct =default);

        // Get Member Health Record 
        Task<HealthRecordViewModel> GetMemberHealthRecord(int memberId, CancellationToken ct = default);

        //Get Member To Update :
        Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);

        // Update Member :
        Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default);

        //Delete Member :
        Task<Result> DeleteMemberAsync(int memberId);
    }
}
