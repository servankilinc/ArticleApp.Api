using Bussines.Abstract;
using Core.Entity;
using Core.Utilities.Result;
using DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Concrete
{
    public class SortListFavUserArticleManeger:ISortListFavUserArticleService
    {
        private readonly ISortListFavUserArticleDal _dal;

        public SortListFavUserArticleManeger(ISortListFavUserArticleDal dal)
        {
            _dal = dal;
        }

        public IResult Add(SortListArticleUserFav sortListArticleUserFav)
        {
            try
            {
                _dal.Add(sortListArticleUserFav);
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
                _dal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<SortListArticleUserFav>> GetAll()
        {
            try
            {
                var data = _dal.GetAll();
                return new DataResultSuccess<List<SortListArticleUserFav>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<SortListArticleUserFav>>("Getirilemedi");
            }
        }

        public IDataResult<SortListArticleUserFav> GetById(int id)
        {
            try
            {
                var data = _dal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<SortListArticleUserFav>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<SortListArticleUserFav>("Getirilemedi");
            }
        }

        public IResult Update(SortListArticleUserFav sortListArticleUserFav)
        {
            try
            {
                _dal.Update(sortListArticleUserFav);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }
    }
}
