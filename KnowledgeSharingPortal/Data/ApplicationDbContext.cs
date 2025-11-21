//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;
//using KnowledgeSharingPortal.Models.Entities;

//namespace KnowledgeSharingPortal.Data
//{
//    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
//    {
//        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
//            : base(options)
//        {
//        }

//        public DbSet<Article> Articles { get; set; }
//        public DbSet<Comment> Comments { get; set; }
//        public DbSet<ArticleLike> ArticleLikes { get; set; }
//        public DbSet<ArticleAttachment> ArticleAttachments { get; set; }
//        public DbSet<ArticleExternalLink> ArticleExternalLinks { get; set; } //added

//        protected override void OnModelCreating(ModelBuilder builder)
//        {
//            base.OnModelCreating(builder);

//            // Configure relationships
//            builder.Entity<Article>()
//                .HasOne(a => a.Author)
//                .WithMany(u => u.Articles)
//                .HasForeignKey(a => a.AuthorId)
//                .OnDelete(DeleteBehavior.Restrict);

//            builder.Entity<Comment>()
//                .HasOne(c => c.Article)
//                .WithMany(a => a.Comments)
//                .HasForeignKey(c => c.ArticleId)
//                .OnDelete(DeleteBehavior.Cascade);

//            builder.Entity<Comment>()
//                .HasOne(c => c.User)
//                .WithMany(u => u.Comments)
//                .HasForeignKey(c => c.UserId)
//                .OnDelete(DeleteBehavior.Restrict);

//            builder.Entity<ArticleLike>()
//                .HasOne(l => l.Article)
//                .WithMany(a => a.Likes)
//                .HasForeignKey(l => l.ArticleId)
//                .OnDelete(DeleteBehavior.Cascade);

//            builder.Entity<ArticleLike>()
//                .HasOne(l => l.User)
//                .WithMany(u => u.Likes)
//                .HasForeignKey(l => l.UserId)
//                .OnDelete(DeleteBehavior.Restrict);

//            // Ensure a user can like an article only once
//            builder.Entity<ArticleLike>()
//                .HasIndex(l => new { l.ArticleId, l.UserId })
//                .IsUnique();

//            // NEW: Configure Article Attachments relationship
//            builder.Entity<ArticleAttachment>() //added
//                .HasOne(a => a.Article)
//                .WithMany(ar => ar.Attachments)
//                .HasForeignKey(a => a.ArticleId)
//                .OnDelete(DeleteBehavior.Cascade);

//            // NEW: Configure Article External Links relationship
//            builder.Entity<ArticleExternalLink>()
//                .HasOne(l => l.Article)
//                .WithMany(a => a.ExternalLinks)
//                .HasForeignKey(l => l.ArticleId)
//                .OnDelete(DeleteBehavior.Cascade);
//        }
//    }
//}

using KnowledgeSharingPortal.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeSharingPortal.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<ArticleAttachment> ArticleAttachments { get; set; }
        public DbSet<ArticleExternalLink> ArticleExternalLinks { get; set; }
        public DbSet<ArticleLike> ArticleLikes { get; set; }
        public DbSet<OtpVerification> OtpVerifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships
            builder.Entity<Article>()
                .HasOne(a => a.Author)
                .WithMany()
                .HasForeignKey(a => a.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>()
                .HasOne(c => c.Article)
                .WithMany(a => a.Comments)
                .HasForeignKey(c => c.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Like>()
                .HasOne(l => l.Article)
                .WithMany(a => a.Likes)
                .HasForeignKey(l => l.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Like>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ArticleAttachment>()
                .HasOne(a => a.Article)
                .WithMany(a => a.Attachments)
                .HasForeignKey(a => a.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ArticleExternalLink>()
                .HasOne(l => l.Article)
                .WithMany(a => a.ExternalLinks)
                .HasForeignKey(l => l.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Explicitly configure the Url column mapping and make fields nullable
            builder.Entity<ArticleExternalLink>(entity =>
            {
                entity.Property(l => l.Url)
                      .HasMaxLength(500)
                      .IsRequired();

                entity.Property(l => l.Title)
                      .HasMaxLength(200)
                      .IsRequired(false); // Make nullable

                entity.Property(l => l.Description)
                      .HasMaxLength(500)
                      .IsRequired(false); // Make nullable
            });

            base.OnModelCreating(builder);

            // Configure OTP verification entity
            builder.Entity<OtpVerification>(entity =>
            {
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => new { e.Email, e.Otp });
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}