using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Interface
{
    // Database :

    public interface IGenericRepository<T> where T : BaseEntity , new()     // Can be Obj in Class  
    {
        // Get By Id :
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

        // Add :
        void AddAsync(T  Tentity);

        // Update :
        void UpdateAsync (T Tentity);

        // Delete :
        void DeleteAsync (T Tentity);

        // Get All: 
        Task<IEnumerable<T>> GetAllAsync(bool tracking = false , CancellationToken ct = default);

        //Check :
        Task<bool> AnyAysnc(Expression<Func< T, bool>> predicate,CancellationToken ct = default );

        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default);

    }
}
