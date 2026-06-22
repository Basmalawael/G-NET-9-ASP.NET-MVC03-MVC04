using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Interface
{ // Call_Constractor 
    // 2
    public interface ITrainerService
    {
        //Get All :
        Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);

        // Create Trainer :
        Task<Result> CreateTrainerAysnc(CreateTrainerViewModel trainer, CancellationToken ct = default);

        //Get Trainer Details :
        Task<TrainerViewModel> GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default);

        //Get Trainer To Update :
        Task<TrainerToUpateViewModel> GetTrainerToUpdateAsync(int memberId, CancellationToken ct = default);

        // Update Trainer :
        Task<Result> UpdateTrainerAysnc(int id , TrainerToUpateViewModel model , CancellationToken ct = default);

        // Delete Trainer :
        Task<Result> DeleteTrainerAsync(int trainerId, CancellationToken ct = default);
    }
}
