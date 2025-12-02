using AutoMapper;
using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.Biography;
using Core.RequestResponseDto.Carousel;
using Core.RequestResponseDto.Category;
using Core.RequestResponseDto.CommentDto;
using Core.RequestResponseDto.FooterLink;
using Core.RequestResponseDto.OperationClaim;
using Core.RequestResponseDto.Sorts;
using Core.RequestResponseDto.Tag;
using Core.RequestResponseDto.User;

namespace WebAPI.AutoMapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {

            CreateMap<CarouselHome, CarouselHomeRequest>().ReverseMap();


            CreateMap<SortListArticle, SortRequestDto>().ReverseMap();
            CreateMap<SortListArticleUserFav, SortRequestDto>().ReverseMap();


            CreateMap<FooterLink, FooterLinkRequestDto>().ReverseMap();


            CreateMap<Biography, BiographyRequestDto>().ReverseMap();


            CreateMap<Tag, TagResponse>().ReverseMap();
            CreateMap<Tag, TagRequset>().ReverseMap();
            CreateMap<Tag, TagRequsetUpdate>().ReverseMap();


            CreateMap<Category, CategoryResponse>().ReverseMap();
            CreateMap<Category, CategoryRequest>().ReverseMap();
            CreateMap<Category, CategoryRequestUpdate>().ReverseMap();


            CreateMap<Comment, CommentResponse>().ReverseMap();
            CreateMap<Comment, CommentRequest>().ReverseMap();


            CreateMap<Answer, AnswerRequest>().ReverseMap();
            CreateMap<Answer, AnswerResponse>().ReverseMap();


            CreateMap<OperationClaim, ClaimResponse>().ReverseMap();
            CreateMap<OperationClaim, ClaimRequest>().ReverseMap();
            CreateMap<OperationClaim, ClaimRequestUpdate>().ReverseMap();



            CreateMap<User, UserResponseIntro>().ReverseMap();
            CreateMap<User, UserUpdateRequest>().ReverseMap();  
              

            CreateMap<Article, ArticleRequest>().ReverseMap();
            CreateMap<Article, ArticleRequestUpdate>().ReverseMap(); 
            CreateMap<Article, ArticleResponseIntrouduce>().ReverseMap(); 


        }
    }
}
