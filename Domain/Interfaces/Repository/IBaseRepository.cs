using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.Repository
{
    public interface IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        Task Insert(TEntity obj);

        Task Update(TEntity obj);

        Task Delete(int id);

        Task<IList<TEntity>> Get();

        Task<TEntity> GetById(int id);
    }
}
