using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.OperationClaim;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EFCore
{
    public class EfOpreationClaimDal : EfRepositoryBase<OperationClaim, DBContextBase>, IOperationClaimDal
    {

        public List<User> GetUsersByClaimId(int claimId)
        {
            using (var context = new DBContextBase())
            {
                return context.Set<UserOperationClaim>().Where(uoc => uoc.OperationClaimId == claimId).Select(uoc => uoc.User).ToList();
            }
        }


        public List<OperationClaim> GetOperationClaimsByUser(int userId)
        {
            using (var context = new DBContextBase())
            {
                var result = from operationClaim in context.OperationClaims
                             join userOperationClaim in context.UserOperationClaims
                                 on operationClaim.Id equals userOperationClaim.OperationClaimId
                             where userOperationClaim.UserId == userId
                             select new OperationClaim { Id = operationClaim.Id, Name = operationClaim.Name };

                return result.ToList();
                //return context.Set<UserOperationClaim>().Where(uoc => uoc.UserId == userId).Select(uoc => uoc.OperationClaim).ToList();
            }
        }

        public void AssignmentAuthority(UserRequestForCalim userRequestForCalim)
        {
            using (var context = new DBContextBase())
            {
                var newAuth = new UserOperationClaim
                {
                    UserId = userRequestForCalim.UserId,
                    OperationClaimId = userRequestForCalim.CalimId
                };

                context.UserOperationClaims.Add(newAuth);
                context.SaveChanges();
            }
        }

        public void DeleteAssignment(UserRequestForCalim userRequestForCalim)
        {
            using (var context = new DBContextBase())
            {
                var userClaim = context.Set<UserOperationClaim>().Where(uo => uo.UserId == userRequestForCalim.UserId && uo.OperationClaimId == userRequestForCalim.CalimId).SingleOrDefault();
                context.Remove(userClaim);
                context.SaveChanges();
            }
        }
         

    }
}
