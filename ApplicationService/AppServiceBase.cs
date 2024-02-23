using ApplicationService.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Services;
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
        public async Task<TEntity> Add<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>
        {
            return await _serviceBase.Add<TValidator>(obj);
        }

        public async void Delete(int id)
        {
            await _serviceBase.Delete(id);
        }

        public async Task<IList<TEntity>> Get()
        {
            return await _serviceBase.Get();
        }

        public async Task<TEntity> GetById(int id)
        {
            return await _serviceBase.GetById(id);
        }

        public async Task<TEntity> Update<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>
        {
            return await _serviceBase.Update<TValidator>(obj);
        }
    }
}
