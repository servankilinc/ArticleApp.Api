using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Category;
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
    public class CategoryManeger : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        public CategoryManeger(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }


        public IResult Add(Category category)
        {
            try
            {
                _categoryDal.Add(category);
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
                _categoryDal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<CategoryResponse>> GetAll()
        {
            try
            {
                var data = _categoryDal.GetCategoryAll();
                return new DataResultSuccess<List<CategoryResponse>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<CategoryResponse>>("Getirilemedi");

            }
        }

        public IDataResult<Category> GetById(int id)
        {
            try
            {
                var data = _categoryDal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<Category>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<Category>("Getirilemedi");

            }
        }

        public IResult Update(Category category)
        {
            try
            {
                _categoryDal.Update(category);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }
    }
}
