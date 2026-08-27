using BusinessLayer.Abstract;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Web_Api.Controllers
{
    public class OperationClaimsController : ControllerBase
    {
        private readonly IOperationClaimService _operationClaimService;

        public OperationClaimsController(IOperationClaimService operationClaimService)
        {
            _operationClaimService = operationClaimService;
        }
        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _operationClaimService.GetAll();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("getclaimsbyid")]
        public IActionResult GetClaimsById(int claimId)
        {
            var result = _operationClaimService.GetClaimsById(claimId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Add(OperationClaim operationClaim)
        {
            var result = _operationClaimService.Add(operationClaim);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result = _operationClaimService.Delete(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("update")]
        public IActionResult Update(OperationClaim operationClaim)
        {
            var result = _operationClaimService.Update(operationClaim);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
