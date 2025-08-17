using Microsoft.EntityFrameworkCore;
using DataAnnotations;

public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.EnableSensitiveDataLogging();
    }


    public DbSet<Product> Products { get; set; }

    // //one to one convention
    // public DbSet<User> User { get; set; }
    // public DbSet<Passport> Passport{ get; set; }

    // //one to many convention
    // public DbSet<Customer> Customer { get; set; }
    // public DbSet<Order> Order{ get; set; }

    // //many to many convention
    // public DbSet<Student> Student { get; set; }
    // public DbSet<Course> Course { get; set; }

    //Data Annotations
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Fluent API configuration example
        modelBuilder.Entity<Product>()
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
    }
}
