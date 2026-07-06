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
    public class MembershipRepository : GenericRepository<MemberShip>,IMembershipRepository
    {
        private readonly GymDbContext _dbcontext;
        public MembershipRepository(GymDbContext dbcontext):base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IEnumerable<MemberShip> GetAllMemberShipsWithMembersAndPlans(Func<MemberShip, bool>? filter = null)
        {
            var memberShips = _dbcontext.MemberShips.Include(m => m.Member).Include(m => m.Plan).Where(filter ?? (_=>true));
            return memberShips;
        }
    }
}
