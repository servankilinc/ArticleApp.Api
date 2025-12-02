using Core.DataAccess;
using Core.Entity;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EFCore
{
    public class EfSortListFavUserArticleDal : EfRepositoryBase<SortListArticleUserFav, DBContextBase>, ISortListFavUserArticleDal
    {
    }
}
