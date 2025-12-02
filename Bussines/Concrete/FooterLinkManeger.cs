using Bussines.Abstract;
using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public class FooterLinkManeger : IFooterLinkService
    {
        private readonly IFooterLinkDal _dal;

        public FooterLinkManeger(IFooterLinkDal dal)
        {
            _dal = dal;
        }
        public IResult Add(FooterLink footerLink)
        {
            try
            {
                _dal.Add(footerLink);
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

        public IDataResult<List<FooterLink>> GetAll()
        {
            try
            {
                var data = _dal.GetAll();
                return new DataResultSuccess<List<FooterLink>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<FooterLink>>("Getirilemedi");
            }
        }

        public IDataResult<FooterLink> GetById(int id)
        {
            try
            {
                var data = _dal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<FooterLink>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<FooterLink>("Getirilemedi");
            }
        }

        public IResult Update(FooterLink footerLink)
        {
            try
            {
                _dal.Update(footerLink);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }   
    }
}
