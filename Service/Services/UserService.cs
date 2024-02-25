using Domain.Entities;
using Domain.Interfaces.Repository;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class UserService : BaseService<User>, IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository) : base(userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Register(User user)
        {
            if (user == null) throw new Exception("No User to create!");

            User userBase = await _userRepository.GetByEmail(user.Email);
            if (userBase != null)
                throw new Exception("Already exists User with the same Email!");

            byte[] salt = GetSalt(new byte[128 / 8]);
            user.Password = EncryptPassword(user.Password, salt);
            user.Salt = salt;

            try
            {
                await _userRepository.Insert(user);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message ?? (ex.InnerException?.Message?.ToString()));
            }
        }

        public async Task Update(User userUpdate)
        {
            User userBase = await _userRepository.GetById(userUpdate.Id);

            if (userBase == null)
                throw new Exception("User not found!");

            try
            {
                await _userRepository.Update(userUpdate);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message ?? (ex.InnerException?.Message?.ToString()));
            }
        }

        public async Task Remove(int id)
        {
            User userBase = await _userRepository.GetById(id);

            if (userBase == null)
                throw new Exception("User not found!");

            try
            {
                await _userRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message ?? (ex.InnerException?.Message?.ToString()));
            }
        }

        public async Task<bool> Login(int id, string password)
        {
            User userBase = await _userRepository.GetById(id);

            if (userBase == null)
                return false;

            string passEncript = EncryptPassword(password, userBase.Salt);

            if (!userBase.Password.Equals(passEncript))
                return false;
            else
                return true;
        }

        private Byte[] GetSalt(byte[] salt)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        private string EncryptPassword(string senha, byte[] salt)
        {
            string passwordEncrypt = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: senha,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return passwordEncrypt;
        }
    }
}
