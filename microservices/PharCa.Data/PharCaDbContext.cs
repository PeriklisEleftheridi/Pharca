// Object Relational Map
using Microsoft.EntityFrameworkCore;

namespace PharCa.Data;

public sealed class PharCaDbContext : DbContext
{
    public PharCaDbContext(DbContextOptions<PharCaDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Brand> Brands => Set<Brand>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("Category", "dbo");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("ID");
            e.Property(x => x.Name).HasColumnName("Name");
            e.Property(x => x.Dscr).HasColumnName("DSCR");
        });

        modelBuilder.Entity<Ingredient>(e =>
        {
            e.ToTable("Ingredients", "dbo");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("ID");
            e.Property(x => x.Name).HasColumnName("Name");
            e.Property(x => x.Treatment).HasColumnName("Treatment");
            e.Property(x => x.Conditions).HasColumnName("Conditions");
            e.Property(x => x.Precautions).HasColumnName("Precautions");
            e.Property(x => x.CommonSideEffects).HasColumnName("Common_side_effects");
            e.Property(x => x.SeriousSideEffects).HasColumnName("Serious_side_effects");
            e.Property(x => x.Important).HasColumnName("Important");
        });

        modelBuilder.Entity<Brand>(e =>
        {
            e.ToTable("Brands", "dbo");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("ID");
            e.Property(x => x.Name).HasColumnName("Name");
            e.Property(x => x.CategoryId).HasColumnName("Category_ID");
            e.Property(x => x.IngredientId).HasColumnName("Ingredient_ID");
            e.Property(x => x.Quantity).HasColumnName("Quantity");
            e.Property(x => x.Dscr).HasColumnName("DSCR");

            e.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Ingredient)
                .WithMany()
                .HasForeignKey(x => x.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
