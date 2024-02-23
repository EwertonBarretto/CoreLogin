using Domain.Entities;
using FluentValidation;

namespace ApplicationService.Interfaces
{
    public interface IAppServiceBase<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity> Add<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>;

        void Delete(int id);

        Task<IList<TEntity>> Get();

        Task<TEntity> GetById(int id);

        Task<TEntity> Update<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>;
    }
}
