using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.OperationClaim;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.Concrete.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Concrete
{
    public class OperationClaimManeger : IOperationClaimService
    {
        private readonly IOperationClaimDal _operationClaimDal;
        public OperationClaimManeger(IOperationClaimDal operationClaimDal)
        {
            _operationClaimDal = operationClaimDal;
        }


        public IDataResult<List<User>> GetUsersByAuthority(int operationClaimId)
        {
            try
            {
                var data = _operationClaimDal.GetUsersByClaimId(operationClaimId);
                return new DataResultSuccess<List<User>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<User>>("Getirilemedi");

            }
        }

         

        public IDataResult<List<OperationClaim>> GetCalimsByUser(int userId)
        {
            try
            {
                var data = _operationClaimDal.GetOperationClaimsByUser(userId);
                return new DataResultSuccess<List<OperationClaim>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<OperationClaim>>("Getirilemedi");
            }
        }


        public IResult AddAuthorityToUser(UserRequestForCalim userRequestForCalim)
        {
            try
            {
                _operationClaimDal.AssignmentAuthority(userRequestForCalim);
                return new ResultSuccess("Yetki başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Yetki eklenemedi");
            }
        }


        public IResult DeleteAuthorityToUser(UserRequestForCalim userRequestForCalim)
        {
            try
            {
                _operationClaimDal.DeleteAssignment(userRequestForCalim);
                return new ResultSuccess("Yeki başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Yetki eklenemedi");
            }
        }





        public IResult Add(OperationClaim operationClaim)
        {
            try
            {
                _operationClaimDal.Add(operationClaim);
                return new ResultSuccess("Başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Eklenemedi");
            }

        }


        public IResult Delete(int id)
        {
            try
            {
                _operationClaimDal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<OperationClaim>> GetAll()
        {
            try
            {
                var data = _operationClaimDal.GetAll();
                return new DataResultSuccess<List<OperationClaim>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<OperationClaim>>("Getirilemedi");

            }
        }

        public IDataResult<OperationClaim> GetById(int id)
        {
            try
            {
                var data = _operationClaimDal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<OperationClaim>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<OperationClaim>("Getirilemedi");

            }
        }
        public IResult Update(OperationClaim operationClaim)
        {
            try
            {
                _operationClaimDal.Update(operationClaim);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }

    }
}
