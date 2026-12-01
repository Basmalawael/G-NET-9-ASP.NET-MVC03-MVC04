using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Interface;
using MVC1.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repository.Classes
{

    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _dbcontext;
        private readonly Dictionary<string, object> _repositories = []; 
        public UnitOfWork(GymDbContext dbcontext , ISessionRepository sessionRepo ,IMembershipRepository membershipRepository)
        {
            _dbcontext = dbcontext;
            SessionRepo = sessionRepo;
            MembershipRepository = membershipRepository;
        }

        public ISessionRepository SessionRepo {get;}

        public IMembershipRepository MembershipRepository { get; }

        public IGenericRepository<T> GetRepository<T>() where T : BaseEntity, new()
        {
            var TypeName = typeof(T).Name;

            // if Exist in Dictionary use it 
            if (_repositories.TryGetValue(TypeName, out object? value))
                return (IGenericRepository<T>)value;

            // if Not Exist 
            //Create Repo => Add Dictionary => Return Repo
            else
            {
                var repo = new GenericRepository<T>(_dbcontext);
                _repositories[TypeName] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _dbcontext.SaveChangesAsync(ct);
    }
}
