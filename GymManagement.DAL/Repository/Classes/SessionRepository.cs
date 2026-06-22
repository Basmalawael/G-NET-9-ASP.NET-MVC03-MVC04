using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        //Date Conection :
        private readonly GymDbContext _dbcontext;
        public SessionRepository(GymDbContext dbcontext): base (dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<int> CountOfBookedSlotsAsync(int sessionId, CancellationToken ct = default)
        {
            return await _dbcontext.Bookings.AsNoTracking().CountAsync(B => B.SessionId == sessionId);
        }

        //Get Session Id :

        public async Task<Session?> GetSessionByIdwithTrainerandcategory(int sessionId, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AsNoTracking().Include(S => S.Trainer).Include(S => S.Category).FirstOrDefaultAsync(S => S.Id == sessionId);
        }


        // Get All Session :
        public async Task<IEnumerable<Session>> GetSessionWithTrainerAndCategory(CancellationToken ct = default)
        {
            var query = _dbcontext.Sessions.AsNoTracking().Include(S => S.Trainer).Include(S => S.Category);
            return await query.ToListAsync();   
        }



    }
}
