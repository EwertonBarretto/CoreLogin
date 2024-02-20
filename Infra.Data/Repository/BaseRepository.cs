using Domain.Entities;
using Domain.Interfaces.AppServices;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repository
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly MySqlDbContext _mySqlDbContext;

        public BaseRepository(MySqlDbContext mySqlDbContext)
        {
            _mySqlDbContext = mySqlDbContext;
        }
        public void Insert(TEntity obj)
        {
            _mySqlDbContext.Set<TEntity>().Add(obj);
            _mySqlDbContext.SaveChanges();
        }

        public void Update(TEntity obj)
        {
            _mySqlDbContext.Entry(obj).State = EntityState.Modified;
            _mySqlDbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            _mySqlDbContext.Set<TEntity>().Remove(Select(id));
            _mySqlDbContext.SaveChanges();
        }

        public IList<TEntity> Select() =>
            _mySqlDbContext.Set<TEntity>().ToList();

        public TEntity Select(int id) =>
            _mySqlDbContext.Set<TEntity>().Find(id);
    }
}
