using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface ISortListFavUserArticleService
    {
        IDataResult<List<SortListArticleUserFav>> GetAll();
        IDataResult<SortListArticleUserFav> GetById(int id);
        IResult Add(SortListArticleUserFav sortListArticleUserFav);
        IResult Delete(int id);
        IResult Update(SortListArticleUserFav sortListArticleUserFav);
    }
}
