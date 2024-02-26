using ApplicationService.DTO;
using Domain.Entities;

namespace ApplicationService.Interfaces
{
    public interface IUserAppService : IAppServiceBase<User>
    {
        Task Register(UserDTO user);
        Task Update(UserDTO user);
        Task<bool> Login(int id, string password);
        Task<UserDTO> GetUserById(int id);
        Task<List<UserDTO>> GetAll();
    }
}
