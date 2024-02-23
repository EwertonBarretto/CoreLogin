using Domain.Entities;

namespace Domain.Interfaces.Services
{
    public interface IUserService : IBaseService<User>
    {
        Task Register(User user);
        Task Update(User user);
        Task Remove(int id);
    }   
}
