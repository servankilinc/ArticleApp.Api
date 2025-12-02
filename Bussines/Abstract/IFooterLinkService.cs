using Core.Entity;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface IFooterLinkService
    {
        IDataResult<List<FooterLink>> GetAll();
        IDataResult<FooterLink> GetById(int id);
        IResult Add(FooterLink footerLink);
        IResult Delete(int id);
        IResult Update(FooterLink footerLink);
    }
}
