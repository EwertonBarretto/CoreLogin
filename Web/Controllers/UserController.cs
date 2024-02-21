using ApplicationService.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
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

        [HttpGet]
        public IActionResult Get()
        {
            IList<User> result = _userApp.Get();
                        
            return result is null || !result.Any() ? NotFound() : Ok(_mapper.Map<UserViewModel>(result));
        }
    }
}
