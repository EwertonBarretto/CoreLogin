using ApplicationService.DTO;
using ApplicationService.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces.Services;

namespace Application
{
    public class UserAppService : AppServiceBase<User>, IUserAppService
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UserAppService(IBaseService<User> serviceBase,
                              IUserService userService,
                              IMapper mapper) : base(serviceBase)
        {
            _mapper = mapper;
            _userService = userService;
        }

        public async Task Register(UserDTO user)
        {
            User newUser = _mapper.Map<User>(user);
            await _userService.Register(newUser);
        }

        public async Task Update(UserDTO user)
        {
            User uptUser = _mapper.Map<User>(user);
            await _userService.Update(uptUser);
        }

        public async Task<bool> Login(int id, string password)
        {
            return await _userService.Login(id, password);
        }
        public async Task<UserDTO> GetUserById(int id)
        {
            return _mapper.Map<UserDTO>(await _userService.GetById(id));
        }
        public async Task<List<UserDTO>> GetAll()
        {
            return _mapper.Map<List<UserDTO>>(await _userService.Get());
        }
    }
}
