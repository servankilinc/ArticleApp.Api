using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.OperationClaim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IOperationClaimDal:IRepository<OperationClaim>
    {
        List<User> GetUsersByClaimId(int claimId);

        List<OperationClaim> GetOperationClaimsByUser(int userId);
        void AssignmentAuthority(UserRequestForCalim userRequestForCalim);
        void DeleteAssignment(UserRequestForCalim userRequestForCalim);
    }
}
