using Core.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.Context
{
    public class DBContextBase:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=.\SQLEXPRESS; Initial Catalog=Hexport; Integrated Security=SSPI;TrustServerCertificate=True;");
        }

        public DbSet<Answer> Answers { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Biography> Biography { get; set; }
        public DbSet<CarouselHome> CarouselHomes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<FooterLink> FooterLinks { get; set; }
        public DbSet<OperationClaim> OperationClaims { get; set; }
        public DbSet<SortListArticle> SortListArticles { get; set; }
        public DbSet<SortListArticleUserFav> SortListArticleUserFavs { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<User> Users { get; set; }


        //  n to n 
        public DbSet<UserOperationClaim> UserOperationClaims{ get; set; }
        public DbSet<Article_Category> Article_Categories { get; set; }
        public DbSet<Article_Tag> Article_Tags { get; set; }
        public DbSet<User_Favorie_Article> User_Favorie_Articles  { get; set; }
        public DbSet<User_Article_Like> User_Article_Likes { get; set; } 
        public DbSet<User_Article_DisLike> User_Article_DisLikes { get; set; }
        public DbSet<User_Comment_Like> User_Comment_Likes { get; set; }
        public DbSet<User_Comment_DisLike> User_Comment_DisLikes { get; set; }
        public DbSet<User_Answer_Like> User_Answer_Likes { get; set; }
        public DbSet<User_Answer_DisLike> User_Answer_DisLikes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            //article-comment 1-n
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Article)
                .WithMany(a => a.Comments)
                .HasForeignKey(c => c.ArticleId);

            //user-comment 1-n
            //modelBuilder.Entity<Comment>()
            //    .HasOne(c => c.User)
            //    .WithMany(u => u.Comments)
            //    .HasForeignKey(c => c.UserId);


            //comment-answer arası 1-n
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Comment)
                .WithMany(c => c.Answers)
                .HasForeignKey(a => a.CommentId);

            // user-answer arası 1-n
            //modelBuilder.Entity<Answer>()
            //    .HasOne(a => a.User)
            //    .WithMany(u => u.Answers)
            //    .HasForeignKey(a => a.UserId);

            // user-article 1-n
            //modelBuilder.Entity<Article>()
            //    .HasOne(a => a.User)
            //    .WithMany(u => u.Articles)
            //    .HasForeignKey(a => a.UserId);



            // MANY-MANY REALATIONS
            modelBuilder.Entity<UserOperationClaim>()
                .HasKey(uoc => new { uoc.UserId, uoc.OperationClaimId});
            modelBuilder.Entity<UserOperationClaim>()
                .HasOne(uoc => uoc.User)
                .WithMany(u => u.UserOperationClaims)
                .HasForeignKey(uoc => uoc.UserId);
            modelBuilder.Entity<UserOperationClaim>()
                .HasOne(uoc => uoc.OperationClaim)
                .WithMany(oc => oc.UserOperationClaims)
                .HasForeignKey(uoc => uoc.OperationClaimId);


            modelBuilder.Entity<Article_Category>()
                .HasKey(ac => new { ac.ArticleId, ac.CategoryId });
            modelBuilder.Entity<Article_Category>()
                .HasOne(ac => ac.Article)
                .WithMany(a => a.Article_Categories)
                .HasForeignKey(ac => ac.ArticleId);
            modelBuilder.Entity<Article_Category>()
                .HasOne(ac => ac.Category)
                .WithMany(c => c.Article_Categories)
                .HasForeignKey(ac => ac.CategoryId);


            modelBuilder.Entity<Article_Tag>()
                .HasKey(at => new { at.ArticleId, at.TagId });
            modelBuilder.Entity<Article_Tag>()
                .HasOne(at => at.Article)
                .WithMany(a => a.Article_Tags)
                .HasForeignKey(at => at.ArticleId);
            modelBuilder.Entity<Article_Tag>()
                .HasOne(at => at.Tag)
                .WithMany(t => t.Article_Tags)
                .HasForeignKey(at => at.TagId);



            modelBuilder.Entity<User_Favorie_Article>()
                .HasKey(f => new { f.UserId, f.ArticleId });
            modelBuilder.Entity<User_Favorie_Article>()
                .HasOne(f => f.User)
                .WithMany(u => u.User_Favorie_Articles)
                .HasForeignKey(f => f.UserId);
            modelBuilder.Entity<User_Favorie_Article>()
                .HasOne(f => f.Article)
                .WithMany(a => a.User_Favorie_Articles)
                .HasForeignKey(a => a.ArticleId); 




            modelBuilder.Entity<User_Article_Like>()
                .HasKey(ual => new { ual.UserId, ual.ArticleId});
            modelBuilder.Entity<User_Article_Like>()
                .HasOne(ual => ual.User)
                .WithMany(u => u.User_Article_Likes)
                .HasForeignKey(ual => ual.UserId);
            modelBuilder.Entity<User_Article_Like>()
                .HasOne(ual => ual.Article)
                .WithMany(a => a.User_Article_Likes)
                .HasForeignKey(ual => ual.ArticleId);
            
            
            modelBuilder.Entity<User_Article_DisLike>()
                .HasKey(uad => new { uad.UserId, uad.ArticleId});
            modelBuilder.Entity<User_Article_DisLike>()
                .HasOne(uad => uad.User)
                .WithMany(u => u.User_Article_DisLikes)
                .HasForeignKey(uad => uad.UserId);
            modelBuilder.Entity<User_Article_DisLike>()
                .HasOne(uad => uad.Article)
                .WithMany(a => a.User_Article_DisLikes)
                .HasForeignKey(uad => uad.ArticleId);


            modelBuilder.Entity<User_Comment_Like>()
                .HasKey(ucl => new { ucl.UserId, ucl.CommentId });
            modelBuilder.Entity<User_Comment_Like>()
                .HasOne(ucl => ucl.User)
                .WithMany(u => u.User_Comment_Likes)
                .HasForeignKey(ucl => ucl.UserId);
            modelBuilder.Entity<User_Comment_Like>()
                .HasOne(ucl => ucl.Comment)
                .WithMany(c => c.User_Comment_Likes)
                .HasForeignKey(ucl => ucl.CommentId);


            modelBuilder.Entity<User_Comment_DisLike>()
                .HasKey(ucd => new { ucd.UserId, ucd.CommentId });
            modelBuilder.Entity<User_Comment_DisLike>()
                .HasOne(ucd => ucd.User)
                .WithMany(u => u.User_Comment_DisLikes)
                .HasForeignKey(ucd => ucd.UserId);
            modelBuilder.Entity<User_Comment_DisLike>()
                .HasOne(ucd => ucd.Comment)
                .WithMany(c => c.User_Comment_DisLikes)
                .HasForeignKey(ucd => ucd.CommentId);



            modelBuilder.Entity<User_Answer_Like>()
                .HasKey(ual => new { ual.UserId, ual.AnwserId });
            modelBuilder.Entity<User_Answer_Like>()
                .HasOne(ual => ual.User)
                .WithMany(u => u.User_Answer_Likes)
                .HasForeignKey(ual => ual.UserId);
            modelBuilder.Entity<User_Answer_Like>()
                .HasOne(ual => ual.Answer)
                .WithMany(a => a.User_Answer_Likes)
                .HasForeignKey(ual => ual.AnwserId);


            modelBuilder.Entity<User_Answer_DisLike>()
                .HasKey(uad => new { uad.UserId, uad.AnwserId });
            modelBuilder.Entity<User_Answer_DisLike>()
                .HasOne(uad => uad.User)
                .WithMany(u => u.User_Answer_DisLikes)
                .HasForeignKey(uad => uad.UserId);
            modelBuilder.Entity<User_Answer_DisLike>()
                .HasOne(uad => uad.Answer)
                .WithMany(a => a.User_Answer_DisLikes)
                .HasForeignKey(uad => uad.AnwserId);



        }
    }
}
