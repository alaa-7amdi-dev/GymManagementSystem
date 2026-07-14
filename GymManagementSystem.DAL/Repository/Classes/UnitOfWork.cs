using GymManagementSystem.DAL.Data.DbContext;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext context;
        private readonly Dictionary<string, Object> repository = [];

        public UnitOfWork(GymDbContext _context , ISessionRepository sessionRepository)
        {
            context = _context;
            SessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var typeName = typeof(TEntity).Name;
            if (repository.TryGetValue(typeName, out object value))
                return  (IGenericRepository<TEntity>)value;
            var repo = new GenericRepository<TEntity>(context);
            repository[typeName] = repo;
            return repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cn = default)
        {
           return await context.SaveChangesAsync(cn);
        }
    }
}
