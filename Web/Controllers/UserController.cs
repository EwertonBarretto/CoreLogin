using ApplicationService.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebPresentetion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[ApiExplorerSettings(IgnoreApi = true)]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService _userApp;

        public UserController(IUserAppService userApp)
        {
            _userApp = userApp;
        }

        [HttpGet]
        public IActionResult Get()
        {
            //return Ok("OKK");
            IList<User> result = _userApp.Get();

            return result is null || !result.Any() ? NotFound() : Ok(result);
        }
    }
}
