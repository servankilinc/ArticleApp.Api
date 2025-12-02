using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface ISortListArticleService
    {
        IDataResult<List<SortListArticle>> GetAll();
        IDataResult<SortListArticle> GetById(int id);
        IResult Add(SortListArticle sortListArticle);
        IResult Delete(int id);
        IResult Update(SortListArticle sortListArticle);
    }
}
