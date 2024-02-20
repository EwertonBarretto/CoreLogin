using ApplicationService.Interfaces;
using Domain.Entities;
using Domain.Interfaces.AppServices;
using FluentValidation;

namespace Application
{
    public class AppServiceBase<TEntity> : IAppServiceBase<TEntity> where TEntity : BaseEntity
    {
        private readonly IBaseService<TEntity> _serviceBase;
        public AppServiceBase(IBaseService<TEntity> serviceBase) 
        {
            _serviceBase = serviceBase;
        }
        public TEntity Add<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>
        {
            return _serviceBase.Add<TValidator>(obj);
        }

        public void Delete(int id)
        {
            _serviceBase.Delete(id);
        }

        public IList<TEntity> Get()
        {
            return _serviceBase.Get();
        }

        public TEntity GetById(int id)
        {
            return _serviceBase.GetById(id);
        }

        public TEntity Update<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>
        {
            return _serviceBase.Update<TValidator>(obj);
        }
    }
}
