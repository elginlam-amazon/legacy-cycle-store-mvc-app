using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Business
{
    public partial class CYCLE_STOREEntities : DbContext
    {
        public CYCLE_STOREEntities()
        {
        }

        public CYCLE_STOREEntities(DbContextOptions<CYCLE_STOREEntities> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; }
        public DbSet<ProductDescription> ProductDescriptions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback for static Common.DataEntities pattern
                var connectionString = Common.ConnectionString;
                if (!string.IsNullOrEmpty(connectionString))
                {
                    optionsBuilder.UseSqlServer(connectionString);
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map to Production schema (AdventureWorks database convention)
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product", "Production");
                entity.HasKey(e => e.ProductID);
                entity.Property(e => e.StandardCost).HasColumnType("money");
                entity.Property(e => e.ListPrice).HasColumnType("money");
                entity.Property(e => e.Weight).HasColumnType("decimal(8,2)");

                entity.HasOne(e => e.ProductSubcategory)
                    .WithMany(s => s.Products)
                    .HasForeignKey(e => e.ProductSubcategoryID)
                    .IsRequired(false);
            });

            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.ToTable("ProductCategory", "Production");
                entity.HasKey(e => e.ProductCategoryID);
            });

            modelBuilder.Entity<ProductSubcategory>(entity =>
            {
                entity.ToTable("ProductSubcategory", "Production");
                entity.HasKey(e => e.ProductSubcategoryID);

                entity.HasOne(e => e.ProductCategory)
                    .WithMany(c => c.ProductSubcategories)
                    .HasForeignKey(e => e.ProductCategoryID);
            });

            modelBuilder.Entity<ProductDescription>(entity =>
            {
                entity.ToTable("ProductDescription", "Production");
                entity.HasKey(e => e.ProductDescriptionID);
            });
        }
    }
}
