using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Interface
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        // Get All , Get By Id , Add , Update , Delete => FromIGeneric 

        Task<IEnumerable<Session>> GetSessionWithTrainerAndCategory(CancellationToken ct = default);

        // Count of Trainer :
        Task<int> CountOfBookedSlotsAsync(int sessionId , CancellationToken ct = default);

        // Method Session Id => GetSessionwithTrainerAndCategory For this Id 
        Task<Session?> GetSessionByIdwithTrainerandcategory(int sessionId , CancellationToken ct = default);




    }
}
