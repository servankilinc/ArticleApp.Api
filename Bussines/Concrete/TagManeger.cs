using Bussines.Abstract;
using Core.Entity;
using Core.Utilities.Result;
using DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Concrete
{
    public class TagManeger : ITagService
    {
        private readonly ITagDal _dal;

        public TagManeger(ITagDal dal)
        {
            _dal = dal;
        }

        public IResult Add(Tag tag)
        {
            try
            {
                _dal.Add(tag);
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
                _dal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<Tag>> GetAll()
        {
            try
            {
                var data = _dal.GetAll();
                return new DataResultSuccess<List<Tag>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<Tag>>("Getirilemedi");
            }
        }

        public IDataResult<Tag> GetById(int id)
        {
            try
            {
                var data = _dal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<Tag>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<Tag>("Getirilemedi");
            }
        }

        public IResult Update(Tag tag)
        {
            try
            {
                _dal.Update(tag);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }
    }
}
