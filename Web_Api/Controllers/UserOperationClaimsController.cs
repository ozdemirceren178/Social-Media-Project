using BusinessLayer.Abstract;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Web_Api.Controllers
{
    public class UserOperationClaimsController : ControllerBase
    {
        [Route("api/[controller]")]
        [ApiController]
        private readonly IUserOperationClaimService _userOperationClaimService;

        public IUserOperationClaimService UserOperationClaimService => _userOperationClaimService;

        public UserOperationClaimsController(IUserOperationClaimService userOperationClaimService)
        {
            _userOperationClaimService = userOperationClaimService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = UserOperationClaimService.GetAll();
            return result.Success ? Ok(result) : BadRequest(result);
        }


        [HttpPost("add")]
        public IActionResult Add(UserOperationClaim useroperationClaim)
        {
            var result = UserOperationClaimService.Add(useroperationClaim);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int userId, int claimId)
        {
            var result = UserOperationClaimService.Delete(userId, claimId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("update")]
        public IActionResult Update(UserOperationClaim useroperationClaim)
        {
            var result = UserOperationClaimService.Update(useroperationClaim);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
