using CrudApi.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }


    public DbSet<Employee> Employees { get; set; }
}