using GymManagementSystem.DAL.Data.DbContext;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _context;
        private readonly DbSet<TEntity> _dbSet;
        public GenericRepository(GymDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();

        }
        public void Add(TEntity entity)
        {
            _dbSet.Add(entity);
           
        }

     

        public Task<bool> AnyAysnc(Expression<Func<TEntity, bool>> pardict, CancellationToken cn)
        {
           return _dbSet.AsNoTracking().AnyAsync(pardict, cn);
            
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? condection = null, CancellationToken cn = default)
        {
            return condection == null ?await _dbSet.AsNoTracking().CountAsync(cn) : await _dbSet.AsNoTracking().CountAsync(condection, cn);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
            
        }

        public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predict, bool Tracking = false, CancellationToken cn = default)
        {
            IQueryable<TEntity?> query = Tracking ? _dbSet : _dbSet.AsNoTracking();
            return query.FirstOrDefaultAsync(predict, cn);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken cn = default)
        {
            IQueryable<TEntity> query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.ToListAsync(cn).ContinueWith(t => (IEnumerable<TEntity>)t.Result, cn);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cn = default) =>await  _dbSet.FindAsync(id,cn);
        

        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
            
        }
    }
}
