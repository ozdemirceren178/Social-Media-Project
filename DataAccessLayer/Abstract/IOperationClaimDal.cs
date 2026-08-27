using Core.DataAccess;
using Core.Entities;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IOperationClaimDal : IEntityRepositories<OperatonClaim>
    {
        List<ClaimDto> GetClaims(Expression<Func<ClaimDto, bool>> filter = null);
    }
}
