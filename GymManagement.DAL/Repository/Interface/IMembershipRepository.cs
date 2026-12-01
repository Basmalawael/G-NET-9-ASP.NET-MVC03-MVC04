using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Interface
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        //  MemberShip هو عبارة عن  (Delegate) يستقبل كائن من نوع
        //  ويقوم بعملية فحص عليه، ثم يُرجع قيمة منطقية (true أو false).

        IEnumerable<MemberShip> GetAllMemberShipsWithMembersAndPlans(Func<MemberShip , bool> ?filter=null);
    }
}
