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
    public interface ISessionService
    {
        // Get All Session 
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default);

        //Create Session
        Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);


        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerDropDown(CancellationToken ct = default);

        Task<IEnumerable<CategorySelectViewModel>> GetCategoryDropDown(CancellationToken ct = default);

        Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId , CancellationToken ct = default);

        //Update 
        //1 
        Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int sessionId, CancellationToken ct = default);

        Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);


        Task<Result> DeleteSessionAsync(int sessionId);

    }
}
