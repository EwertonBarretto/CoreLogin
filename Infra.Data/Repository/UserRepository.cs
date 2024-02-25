using Domain.Entities;
using Domain.Interfaces.Repository;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Data.Repository
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(MySqlDbContext mySqlDbContext) : base(mySqlDbContext)
        {
        }

        public async Task<User> GetByEmail(string Email)
        {
            if (Email == null) return new User();
            var result = await _mySqlDbContext.User.Where(w => w.Email.Equals(Email)).SingleOrDefaultAsync();
            return result;
        }
    }
}
