using Microsoft.EntityFrameworkCore;
using EmployeeCRUDAPI.Models;

namespace EmployeeCRUDAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed initial employee data
            modelBuilder.Entity<Employee>().HasData(
                new Employee 
                { 
                    Id = 1, 
                    FirstName = "Nikhil", 
                    LastName = "Sharma", 
                    Email = "mr.nikhil.sharma04@gmail.com", 
                    Department = "Engineering", 
                    Salary = 95000, 
                    DateJoined = new DateTime(2025, 1, 15) 
                },
                new Employee 
                { 
                    Id = 2, 
                    FirstName = "Jane", 
                    LastName = "Doe", 
                    Email = "jane.doe@example.com", 
                    Department = "Marketing", 
                    Salary = 75000, 
                    DateJoined = new DateTime(2025, 3, 10) 
                }
            );
        }
    }
}
