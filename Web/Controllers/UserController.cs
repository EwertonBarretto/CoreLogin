using ApplicationService.DTO;
using ApplicationService.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace WebPresentetion.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService _userApp;

        public UserController(IUserAppService userApp, IMapper mapper)
        {
            _userApp = userApp;
        }

        [HttpPost]
        public async Task<IActionResult> Post(UserDTO newUser)
        {
            if (newUser == null)
            {
                return BadRequest("All informations are required!");
            }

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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IList<UserDTO> result = await _userApp.GetAll();

            return result is null || !result.Any() ? NotFound() : Ok((result));
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            UserDTO result = await _userApp.GetUserById(id);

            return result is null ? NotFound() : Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put(UserDTO user)
        {
            try
            {
                await _userApp.Update(user);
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
