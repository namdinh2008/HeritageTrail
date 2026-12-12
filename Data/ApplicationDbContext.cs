using HeritageTrail.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<HeritageSite> HeritageSites => Set<HeritageSite>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventInterest> EventInterests => Set<EventInterest>();
    public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();
    public DbSet<ContactQuery> ContactQueries => Set<ContactQuery>();
    public DbSet<AboutContent> AboutContents => Set<AboutContent>();
    public DbSet<CategoryActivityHistory> CategoryActivityHistories => Set<CategoryActivityHistory>();
    public DbSet<HeritageSiteRelation> HeritageSiteRelations => Set<HeritageSiteRelation>();
    public DbSet<OtherLocation> OtherLocations => Set<OtherLocation>();
    public DbSet<Invitation> Invitations => Set<Invitation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<HeritageSite>()
            .HasOne(x => x.Category).WithMany(x => x.HeritageSites)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Comment>()
            .HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<EventInterest>()
            .HasIndex(x => new { x.EventId, x.UserId }).IsUnique();

        builder.Entity<EventInterest>()
            .HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Event>()
            .HasOne(x => x.Category).WithMany(x => x.Events)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CategoryActivityHistory>()
            .HasOne(x => x.Category).WithMany()
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

        // Quan he N-N di san lien quan (dung Restrict de tranh multiple cascade paths tren SQL Server)
        builder.Entity<HeritageSiteRelation>()
            .HasKey(x => new { x.SourceSiteId, x.RelatedSiteId });

        builder.Entity<HeritageSiteRelation>()
            .HasOne(x => x.SourceSite)
            .WithMany(x => x.RelatedSiteLinks)
            .HasForeignKey(x => x.SourceSiteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<HeritageSiteRelation>()
            .HasOne(x => x.RelatedSite)
            .WithMany()
            .HasForeignKey(x => x.RelatedSiteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Quan he cho Invitations va ContactQueries (Restrict tranh cascade conflict)
        builder.Entity<Invitation>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Invitation>()
            .HasOne(x => x.HeritageSite)
            .WithMany()
            .HasForeignKey(x => x.HeritageSiteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ContactQuery>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
