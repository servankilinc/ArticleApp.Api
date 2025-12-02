using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface ICategoryDal:IRepository<Category>
    {
        public List<CategoryResponse> GetCategoryAll();
    }
}
