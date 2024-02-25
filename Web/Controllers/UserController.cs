using ApplicationService.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;
using WebPresentetion.ViewModel;

namespace WebPresentetion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService _userApp;
        private readonly IMapper _mapper;

        public UserController(IUserAppService userApp, IMapper mapper)
        {
            _mapper = mapper;
            _userApp = userApp;
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Post(UserViewModel newUserViewModel)
        {
            if (newUserViewModel == null)
            {
                return BadRequest("All informations are required!");
            }

            User newUser = _mapper.Map<User>(newUserViewModel);

            try
            {
                await _userApp.Register(newUser);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"Failed to register user {ex.Message}");
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            IList<User> result = await _userApp.Get();

            return result is null || !result.Any() ? NotFound() : Ok(_mapper.Map<List<UserViewModel>>(result));
        }

        [HttpGet("getById")]
        public async Task<IActionResult> GetById(int id)
        {
            User result = await _userApp.GetById(id);

            return result is null ? NotFound() : Ok(_mapper.Map<UserViewModel>(result));
        }

        [HttpPut]
        public async Task<IActionResult> Put(UserViewModel user)
        {
            User userUpdate = _mapper.Map<User>(user);

            try
            {
                await _userApp.Update(userUpdate);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"Failed to update user {ex.Message}");
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(int id, string password)
        {
            try
            {
                return Ok(await _userApp.Login(id, password));
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("found"))
                    NotFound(ex.Message);

                return BadRequest($"Failed to update user {ex.Message}");
            }
        }
    }
}
