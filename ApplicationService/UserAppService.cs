using ApplicationService.Interfaces;
using Domain.Entities;
using Domain.Interfaces.AppServices;

namespace Application
{
    public class UserAppService : AppServiceBase<User>, IUserAppService
    {
        public UserAppService(IBaseService<User> serviceBase) : base(serviceBase)
        {
        }
    }
}
