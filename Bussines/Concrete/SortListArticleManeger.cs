using Bussines.Abstract;
using Core.Entity;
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
    public class SortListArticleManeger : ISortListArticleService
    {
        private readonly ISortListArticleDal _sortListArticleDal;

        public SortListArticleManeger(ISortListArticleDal sortListArticleDal)
        {
            _sortListArticleDal = sortListArticleDal;
        }

        public IResult Add(SortListArticle sortListArticle)
        {
            try
            {
                _sortListArticleDal.Add(sortListArticle);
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
                _sortListArticleDal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<SortListArticle>> GetAll()
        {
            try
            {
                var data = _sortListArticleDal.GetAll();
                return new DataResultSuccess<List<SortListArticle>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<SortListArticle>>("Getirilemedi");
            }
        }

        public IDataResult<SortListArticle> GetById(int id)
        {
            try
            {
                var data = _sortListArticleDal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<SortListArticle>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<SortListArticle>("Getirilemedi");
            }
        }

        public IResult Update(SortListArticle sortListArticle)
        {
            try
            {
                _sortListArticleDal.Update(sortListArticle);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }
    }
}
