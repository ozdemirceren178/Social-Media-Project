using Core.Entities;
using Core.Service;
using Core.Utilities.Result.Abstract;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IOperationClaimService : IServiceRepository<OperatonClaim>
    {
        IDataResult<List<ClaimDto>> GetClaimsById(int claimId);
    }
}
