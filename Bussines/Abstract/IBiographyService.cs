using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface IBiographyService
    {
        IDataResult<Biography> Get();
        IResult Add(Biography biography); 
        IResult Update(Biography biography);
    }
}
