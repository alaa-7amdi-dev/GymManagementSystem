using GymManagementSystem.DAL.Models;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {

        Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken cn = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken cn = default);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<bool> AnyAysnc(Expression<Func<TEntity,bool>> pardict , CancellationToken cn);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity,bool>> predict,bool Tracking =false,CancellationToken cn=default);
        Task<int> CountAsync(Expression<Func<TEntity,bool>>? condection=null ,CancellationToken cn=default);
    }
}
