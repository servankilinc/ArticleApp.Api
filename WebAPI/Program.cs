using Bussines.Abstract;
using Bussines.Auth;
using Bussines.Concrete;
using Core.Utilities.Security;
using Core.Utilities.Security.Jwt;
using DataAccess.Abstract;
using DataAccess.Concrete.EFCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);






// ***************** SWAGGER AUTH CONFIG
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });

    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});




// ***************** JSON SERIALABLE 
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles; // veya IgnoreCycles
    });

// *****************
var _tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>();

builder.Services.Configure<TokenOptions>(
    builder.Configuration.GetSection("TokenOptions"));
// *****************



// **********************************  INJECTIONS **********************************  

// --------> DATAACCESS LAYER INJECTIONS 


builder.Services.AddScoped<IAnswerDal, EfAnswerDal>();
builder.Services.AddScoped<IArticleDal, EfArticleDal>(); 
builder.Services.AddScoped<IBiographyDal, EfBiographyDal>();
builder.Services.AddScoped<ICarouselHomeDal, EfCarouselHomeDal>();
builder.Services.AddScoped<ICategoryDal, EfCategoryDal>();
builder.Services.AddScoped<ICommentDal, EfCommentDal>();
builder.Services.AddScoped<IFooterLinkDal, EfFooterLinkDal>();
builder.Services.AddScoped<IOperationClaimDal, EfOpreationClaimDal>();
builder.Services.AddScoped<ISortListArticleDal, EfSortListArticleDal>();
builder.Services.AddScoped<ISortListFavUserArticleDal, EfSortListFavUserArticleDal>();
builder.Services.AddScoped<ITagDal, EfTagDal>();
builder.Services.AddScoped<IUserDal, EfUserDal>();




// --------> SERVICE INJECTIONS
builder.Services.AddScoped<IAnswerService, AnswerManeger>();
builder.Services.AddScoped<IArticleService, ArticleManeger>();
builder.Services.AddScoped<IBiographyService, BiographyManeger>();
builder.Services.AddScoped<ICarouselHomeService, CarouselHomeManeger>();
builder.Services.AddScoped<ICategoryService, CategoryManeger>();
builder.Services.AddScoped<ICommentService, CommentManeger>();
builder.Services.AddScoped<IFooterLinkService, FooterLinkManeger>();
builder.Services.AddScoped<IOperationClaimService, OperationClaimManeger>(); 
builder.Services.AddScoped<ISortListArticleService, SortListArticleManeger>();
builder.Services.AddScoped<ISortListFavUserArticleService, SortListFavUserArticleManeger>();
builder.Services.AddScoped<ITagService, TagManeger>(); 
builder.Services.AddScoped<IUserService, UserManeger>();

// --------> AUTH INJECTIONS 
builder.Services.AddScoped<IAuthService, AuthManeger>(); 

// --------> TOKEN HELPER INJECTIONS 
builder.Services.AddScoped<ITokenHelper, JwtHelper>(); 

// **********************************  INJECTIONS **********************************  



// *****************
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
// *****************



// *****************
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin",
        builder => builder.WithOrigins("http://localhost:3000", "https://localhost:7261", "http://localhost:5199"));
});
// *****************



// *****************
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = _tokenOptions.Issuer, //tokenOptions.Issuer
            ValidAudience = _tokenOptions.Audience, //tokenOptions.Audience
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOptions.SecurityKey))
        };
    });
// *****************





builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();






// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();



// ********************** Authentication için ********************** 
app.UseAuthentication();    // giriþ anahtar iþlemleri
// ********************** Authentication için ********************** 

// ********************** CORS için ********************** 
app.UseCors(builder => builder.WithOrigins("http://localhost:3000", "https://localhost:7261", "http://localhost:5199").AllowAnyHeader().AllowAnyMethod());
// ********************** CORS için ********************** 


app.UseAuthorization();

app.MapControllers();

app.Run();
