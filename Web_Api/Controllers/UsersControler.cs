using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using Core.Entities;
using Core.Utilities.Result.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using Entities.DTOS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;
using IResult = Core.Utilities.Result.Abstract.IResult;

namespace Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersControler : ControllerBase
    {
        /*UserManager manager = new UserManager(new EfUserDal);
        tavsiye edilmez. esnek değil. bağımlı */

        private IUserService _userService;
        public UsersControler(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet("getall")]
        public ActionResult GetAll()
        {
            IDataResult<List<User>> result = _userService.GetAll();
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpGet("getbyid")]
        public IActionResult GetById(int id)
        {
            IDataResult<UserDTO> result = _userService.GetUserDTOById(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Add(User user)
        {
            IResult result = _userService.Add(user);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpDelete("delete")]
        public IActionResult Delete([FromForm]int id)
        {
            IResult result = _userService.Delete(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpPut("update")]
        public IActionResult Update(UserDTO user)
        {
            IResult result = _userService.UpdateByDto(user);
            return result.Success ? Ok(result) : BadRequest(result);
        }

    }
}
