using Domain.Entities;
using Domain.Interfaces.Repository;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infra.Data.Repository
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly MySqlDbContext _mySqlDbContext;

        public BaseRepository(MySqlDbContext mySqlDbContext)
        {
            _mySqlDbContext = mySqlDbContext;
        }
        public async Task Insert(TEntity obj)
        {
            await _mySqlDbContext.Set<TEntity>().AddAsync(obj);
            await _mySqlDbContext.SaveChangesAsync();
        }

        public async Task Update(TEntity obj)
        {
            _mySqlDbContext.Entry(obj).State = EntityState.Modified;
            await _mySqlDbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            _mySqlDbContext.Set<TEntity>().Remove(await GetById(id));
            await _mySqlDbContext.SaveChangesAsync();
        }

        public async Task<IList<TEntity>> Get() =>
            await _mySqlDbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity> GetById(int id) =>
            await _mySqlDbContext.Set<TEntity>().FindAsync(id);
    }
}
