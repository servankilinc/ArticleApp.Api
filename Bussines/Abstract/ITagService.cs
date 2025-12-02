using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface ITagService
    {
        IDataResult<List<Tag>> GetAll();
        IDataResult<Tag> GetById(int id);
        IResult Add(Tag tag);
        IResult Delete(int id);
        IResult Update(Tag tag);
    }
}
