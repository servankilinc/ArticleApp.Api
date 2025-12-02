using Core.Entity;
using Core.RequestResponseDto.OperationClaim;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface IOperationClaimService
    {
        IDataResult<List<User>> GetUsersByAuthority(int operationClaimId);


        IDataResult<List<OperationClaim>> GetCalimsByUser(int userId);
        IResult AddAuthorityToUser(UserRequestForCalim userRequestForCalim);
        IResult DeleteAuthorityToUser(UserRequestForCalim userRequestForCalim);



        IDataResult<List<OperationClaim>> GetAll();
        IDataResult<OperationClaim> GetById(int id);
        IResult Add(OperationClaim operationClaim);
        IResult Delete(int id);
        IResult Update(OperationClaim operationClaim);
    }
}
