using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity, new()
    {
        //Database Conection:

        private readonly GymDbContext _dbcontext;
        public GenericRepository(GymDbContext dbcontext)
        {
             _dbcontext = dbcontext;                
        }

       // Add :
        public  void AddAsync(T Tentity)
        {
            _dbcontext.Set<T>().Add(Tentity); //Add Local
        }

        //Any Aysnc :
        public async Task<bool> AnyAysnc(Expression<Func<T, bool>> Predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().AsNoTracking().AnyAsync(Predicate,ct);
;        }

        // Delted Aysnc :

        public  void DeleteAsync(T Tentity)
        {
            _dbcontext.Set<T>().Remove(Tentity);
        }
        //
        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            //IQueryable علي مستوي الدانا بيز   ,,<IEnumerable> علي مستوي الابلكيشن 
                                                   //True                        false 
            IQueryable<T> Query = tracking ? _dbcontext.Set<T>() : _dbcontext.Set<T>().AsNoTracking();

            return await Query.FirstOrDefaultAsync(predicate ,ct);
        }
          
        //Get All Async :

        public async Task<IEnumerable<T>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
           IQueryable<T> query = tracking ? _dbcontext.Set<T>() : _dbcontext.Set<T>().AsNoTracking();
            return await query.ToListAsync();
        }

        // Get ByIdAsync :

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)

         => await _dbcontext.Set<T>().FindAsync(id, ct);

        //Update Async :

        public  void UpdateAsync(T Tentity)
        {
           _dbcontext.Set<T>().Update(Tentity);
        

        }
    }
}
