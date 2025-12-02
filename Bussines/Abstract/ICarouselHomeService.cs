using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface ICarouselHomeService
    {
        IDataResult<List<CarouselHome>> GetAll();
        IDataResult<CarouselHome> GetById(int id);
        IResult Add(CarouselHome carouselHome);
        IResult Delete(int id);
        IResult Update(CarouselHome carouselHome);
    }
}
