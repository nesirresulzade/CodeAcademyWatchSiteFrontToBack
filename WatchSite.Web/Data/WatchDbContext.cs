using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Models;

namespace WatchSite.Web.Data;

public sealed class WatchDbContext(DbContextOptions<WatchDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Expert> Experts => Set<Expert>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Score> Scores => Set<Score>();
    public DbSet<Guide> Guides => Set<Guide>();
    public DbSet<Slide> Slides => Set<Slide>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Subscription>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<Product>().Property(x => x.Price).HasPrecision(12, 2);
        builder.Entity<Product>().ToTable(t => t.HasCheckConstraint("CK_Product_Price", "[Price] > 0"));
        builder.Entity<Score>().ToTable(t => t.HasCheckConstraint("CK_Score_Value", "[Value] BETWEEN 0 AND 100"));
        InitialContent.Configure(builder);
    }
}
