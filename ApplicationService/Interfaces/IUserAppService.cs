using Domain.Entities;

namespace ApplicationService.Interfaces
{
    public interface IUserAppService : IAppServiceBase<User>
    {
        Task Register(User user);
        Task Update(User user);
    }
}
