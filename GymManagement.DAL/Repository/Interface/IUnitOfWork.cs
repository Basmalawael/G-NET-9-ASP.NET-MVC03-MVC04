using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Interface
{
    public interface IUnitOfWork
    {
        // Get Repository :
        IGenericRepository<T> GetRepository<T>() where T : BaseEntity, new();
        // SaveChanges :
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        // SessionRepo
        public ISessionRepository SessionRepo { get; }

        //MemberShip 
        public IMembershipRepository MembershipRepository { get; }

    }
}
