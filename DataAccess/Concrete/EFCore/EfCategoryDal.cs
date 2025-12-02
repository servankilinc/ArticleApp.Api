using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.Category;
using Core.RequestResponseDto.Tag;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EFCore
{
    public class EfCategoryDal : EfRepositoryBase<Category, DBContextBase>, ICategoryDal
    {
        public List<CategoryResponse> GetCategoryAll()
        {
            using (var context = new DBContextBase())
            {
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                var categories = context.Categories.Select(c=> new CategoryResponse() { ArticleCount= c.Article_Categories.Where(ac=>ac.CategoryId ==  c.Id).Count(), Id= c.Id, Name=c.Name, BannerImage=c.BannerImage, Svg= c.Svg }).ToList();
                 
                return categories;
            }
        }
    }
}
