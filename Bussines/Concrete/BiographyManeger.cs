using Bussines.Abstract;
using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public class BiographyManeger : IBiographyService
    {
        private readonly IBiographyDal _dal;

        public BiographyManeger(IBiographyDal dal)
        {
            _dal = dal;
        }

        public IResult Add(Biography biography)
        {
            try
            {
                if(_dal.GetAll().Count  > 0)
                {
                    return new ResultError("Zaten bilgi girmişsiniz yalnızca var olan bilgileri günceleyebiliriniz.");
                }
                _dal.Add(biography);
                return new ResultSuccess("Başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Eklenemedi");
            }
        } 

        public IDataResult<Biography> Get()
        {
            try
            {
                var data = _dal.GetAll().LastOrDefault();
                return new DataResultSuccess<Biography>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<Biography>("Getirilemedi");
            }
        } 


        public IResult Update(Biography biography)
        {
            try
            {
                _dal.Update(biography);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }   
    }
}
