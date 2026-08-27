using BusinessLayer.Abstract;
using Entities.DTOS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public IActionResult Login(userFORLOGINDTO user)
        {
            var userToLogin = _authService.Login(user);
            if (!userToLogin.Success)
            {
                return BadRequest(userToLogin);
            }
            var result = _authService.CreateAccessToken(userToLogin.Data);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpPost("register")]
        public IActionResult Register(userForRegisterDTO userForRegisterDTO)
        {
            var userExist = _authService.UserExist(userForRegisterDTO.Email);
            if (!userExist.Success)
            {
                return BadRequest(userExist);
            }
            var registerResult = _authService.Register(userForRegisterDTO, userForRegisterDTO.Password);
            var result = _authService.CreateAccessToken(registerResult.Data);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
