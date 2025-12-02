using Core.DataAccess;
using Core.Entity;
using DataAccess.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface ITagDal : IRepository<Tag>
    {
    }
}
