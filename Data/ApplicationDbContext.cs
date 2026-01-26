using CrudApi.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }


    public DbSet<Employee> Employees { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookAuthors> BookAuthors { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<BookCategory> BookCategories { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Inventory> Inventories { get; set; }




    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite keys for join tables
        modelBuilder.Entity<BookAuthors>(entity =>
        {
            entity.HasKey(ba => new { ba.BookId, ba.AuthorId });

            // Prevent deleting Author if books exist
            entity.HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookCategory>(entity =>
        {
            entity.HasKey(bc => new { bc.BookId, bc.CategoryId });

            // Prevent deleting Category if books exist
            entity.HasOne(bc => bc.Category)
                .WithMany(c => c.BookCategories)
                .HasForeignKey(bc => bc.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Prevent cascade deletion of Organization
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasOne(u => u.Organization)
                .WithMany(o => o.Users)
                .HasForeignKey(u => u.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.HasOne(s => s.Organization)
                .WithMany(o => o.Stores)
                .HasForeignKey(s => s.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasOne(b => b.Organization)
                .WithMany()
                .HasForeignKey(b => b.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(b => new { b.ISBN, b.OrganizationId }).IsUnique();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasOne(c => c.Organization)
                .WithMany()
                .HasForeignKey(c => c.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        });


        // Audit log
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.UserId);
            entity.HasIndex(a => a.Timestamp);
        });

        // Review
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => new { r.BookId, r.UserId }).IsUnique();
        });

        // Inventory
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.HasIndex(i => new { i.BookId, i.StoreId }).IsUnique();
            
            entity.HasOne(i => i.Book)
                .WithMany()
                 .HasForeignKey(i => i.BookId) 
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.Store)
                .WithMany()
                .HasForeignKey(i => i.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => i.BookId);
            entity.HasIndex(i => i.StoreId);
        });
    }
}