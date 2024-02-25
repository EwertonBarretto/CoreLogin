using ApplicationService.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Services;

namespace Application
{
    public class UserAppService : AppServiceBase<User>, IUserAppService
    {
        private readonly IUserService _userService;
        public UserAppService(IBaseService<User> serviceBase, IUserService userService) : base(serviceBase)
        {
            _userService = userService;
        }

        public async Task Register(User user)
        {
            await _userService.Register(user);
        }

        public async Task Update(User user)
        {
            await _userService.Update(user);
        }

        public async Task<bool> Login(int id, string password)
        {
            return await _userService.Login(id, password);
        }
    }
}
