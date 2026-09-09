using AssembleX.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AssembleX.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Manufacturer> Manufacturers { get; set; } = null!;
        public DbSet<Component> Components { get; set; } = null!;
        public DbSet<RetailerListing> RetailerListings { get; set; } = null!;
        public DbSet<PcBuild> PcBuilds { get; set; } = null!;
        public DbSet<BuildItem> BuildItems { get; set; } = null!;
        public DbSet<ComponentReview> ComponentReviews { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Category configuration
            builder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Slug).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.Slug).IsUnique();
                entity.Property(c => c.IconClass).HasMaxLength(50);
                entity.Property(c => c.Description).HasMaxLength(500);
            });

            // Manufacturer configuration
            builder.Entity<Manufacturer>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Slug).IsRequired().HasMaxLength(100);
                entity.HasIndex(m => m.Slug).IsUnique();
                entity.Property(m => m.WebsiteUrl).HasMaxLength(250);
                entity.Property(m => m.LogoUrl).HasMaxLength(250);
                entity.Property(m => m.Country).HasMaxLength(100);
            });

            // Component configuration
            builder.Entity<Component>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.ModelName).IsRequired().HasMaxLength(200);
                entity.Property(c => c.PartNumber).HasMaxLength(100);
                entity.Property(c => c.BasePrice).HasPrecision(18, 2);
                entity.Property(c => c.Socket).HasMaxLength(50);
                entity.Property(c => c.FormFactor).HasMaxLength(50);
                entity.Property(c => c.ImageUrl).HasMaxLength(500);

                entity.HasOne(c => c.Category)
                    .WithMany(cat => cat.Components)
                    .HasForeignKey(c => c.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Manufacturer)
                    .WithMany(m => m.Components)
                    .HasForeignKey(c => c.ManufacturerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // RetailerListing configuration
            builder.Entity<RetailerListing>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.RetailerName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.ProductUrl).IsRequired().HasMaxLength(1000);
                entity.Property(r => r.CurrentPrice).HasPrecision(18, 2);

                entity.HasOne(r => r.Component)
                    .WithMany(c => c.RetailerListings)
                    .HasForeignKey(r => r.ComponentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // PcBuild configuration
            builder.Entity<PcBuild>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.BuildName).IsRequired().HasMaxLength(150);
                entity.Property(b => b.Description).HasMaxLength(1000);
                entity.Property(b => b.ShareCode).IsRequired().HasMaxLength(50);
                entity.HasIndex(b => b.ShareCode).IsUnique();
                entity.Property(b => b.TotalPrice).HasPrecision(18, 2);
                entity.Property(b => b.UserDisplayName).HasMaxLength(100);
            });

            // BuildItem configuration
            builder.Entity<BuildItem>(entity =>
            {
                entity.HasKey(bi => bi.Id);
                entity.Property(bi => bi.UnitPriceAtAddition).HasPrecision(18, 2);

                entity.HasOne(bi => bi.PcBuild)
                    .WithMany(b => b.BuildItems)
                    .HasForeignKey(bi => bi.PcBuildId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(bi => bi.Component)
                    .WithMany(c => c.BuildItems)
                    .HasForeignKey(bi => bi.ComponentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ComponentReview configuration
            builder.Entity<ComponentReview>(entity =>
            {
                entity.HasKey(cr => cr.Id);
                entity.Property(cr => cr.UserId).IsRequired().HasMaxLength(450);
                entity.Property(cr => cr.UserName).HasMaxLength(100);
                entity.Property(cr => cr.Comment).HasMaxLength(1000);

                entity.HasOne(cr => cr.Component)
                    .WithMany(c => c.Reviews)
                    .HasForeignKey(cr => cr.ComponentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
