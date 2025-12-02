using Core.Entity;
using Core.RequestResponseDto.Category;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface ICategoryService
    {
        IDataResult<List<CategoryResponse>> GetAll();
        IDataResult<Category> GetById(int id);
        IResult Add(Category category);
        IResult Delete(int id);
        IResult Update(Category category);
    }
}
