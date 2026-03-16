using Microsoft.EntityFrameworkCore;
using NovitskyPartnersLib.Models;

namespace NovitskyPartnersLib.Data
{
    public class PartnersDbContext : DbContext
    {
        public DbSet<PartnerType> PartnerTypes { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Database=novitskiy_partners;Username=app;Password=123456789");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PartnerType>(entity =>
            {
                entity.ToTable("partner_types", "app");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<ProductType>(entity =>
            {
                entity.ToTable("product_types", "app");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("products", "app");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.ProductTypeId).HasColumnName("product_type_id").IsRequired();
                entity.Property(e => e.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
                entity.Property(e => e.Article).HasColumnName("article").IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Price).HasColumnName("price").IsRequired().HasColumnType("decimal(10,2)");

                entity.HasIndex(e => e.Article).IsUnique();
                entity.HasIndex(e => e.ProductTypeId);

                entity.HasOne(e => e.ProductType)
                    .WithMany(t => t.Products)
                    .HasForeignKey(e => e.ProductTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Partner>(entity =>
            {
                entity.ToTable("partners", "app");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.PartnerTypeId).HasColumnName("partner_type_id").IsRequired();
                entity.Property(e => e.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
                entity.Property(e => e.DirectorName).HasColumnName("director_name").IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).HasColumnName("email").IsRequired().HasMaxLength(100);
                entity.Property(e => e.Phone).HasColumnName("phone").IsRequired().HasMaxLength(20);
                entity.Property(e => e.Address).HasColumnName("address").IsRequired();
                entity.Property(e => e.Rating).HasColumnName("rating").IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasIndex(e => e.PartnerTypeId);
                entity.HasIndex(e => e.Rating);

                entity.HasOne(e => e.PartnerType)
                    .WithMany(t => t.Partners)
                    .HasForeignKey(e => e.PartnerTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.ToTable("sales", "app");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.PartnerId).HasColumnName("partner_id").IsRequired();
                entity.Property(e => e.ProductId).HasColumnName("product_id").IsRequired();
                entity.Property(e => e.Quantity).HasColumnName("quantity").IsRequired();
                entity.Property(e => e.SaleDate).HasColumnName("sale_date").IsRequired().HasDefaultValueSql("CURRENT_DATE");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasIndex(e => e.PartnerId);
                entity.HasIndex(e => e.ProductId);
                entity.HasIndex(e => e.SaleDate);

                entity.HasOne(e => e.Partner)
                    .WithMany(p => p.Sales)
                    .HasForeignKey(e => e.PartnerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.Sales)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}