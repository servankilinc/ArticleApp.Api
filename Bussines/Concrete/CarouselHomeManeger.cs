using Bussines.Abstract;
using Core.Entity;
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
    public class CarouselHomeManeger : ICarouselHomeService
    {
        private readonly ICarouselHomeDal _carouselHomeDal;

        public CarouselHomeManeger(ICarouselHomeDal carouselHomeDal)
        {
            _carouselHomeDal = carouselHomeDal;
        }

        public IResult Add(CarouselHome carouselHome)
        {
            try
            {
                _carouselHomeDal.Add(carouselHome);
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
                _carouselHomeDal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<CarouselHome>> GetAll()
        {
            try
            {
                var data = _carouselHomeDal.GetAll();
                return new DataResultSuccess<List<CarouselHome>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<CarouselHome>>("Getirilemedi");
            }
        }

        public IDataResult<CarouselHome> GetById(int id)
        {
            try
            {
                var data = _carouselHomeDal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<CarouselHome>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<CarouselHome>("Getirilemedi");
            }
        }

        public IResult Update(CarouselHome carouselHome)
        {
            try
            {
                _carouselHomeDal.Update(carouselHome);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }
    }
}