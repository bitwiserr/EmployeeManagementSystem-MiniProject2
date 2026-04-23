using Microsoft.EntityFrameworkCore;
using EMS.API.Models;

namespace EMS.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>().HasIndex(e => e.Email).IsUnique();
        modelBuilder.Entity<AppUser>().HasIndex(u => u.Username).IsUnique();

        // employees (15 records)
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FirstName = "Paila", LastName = "Nookambika", Email = "ambika@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 1200000, JoinDate = new DateTime(2022, 1, 15), Status = "Active" },
            new Employee { Id = 2, FirstName = "paidi", LastName = "Ambika", Email = "paidi@company.com", Phone = "9876543211", Department = "Marketing", Designation = "Marketing Manager", Salary = 950000, JoinDate = new DateTime(2021, 11, 20), Status = "Active" },
            new Employee { Id = 3, FirstName = "modi", LastName = "Anitha", Email = "anita@company.com", Phone = "9876543212", Department = "HR", Designation = "HR Executive", Salary = 650000, JoinDate = new DateTime(2023, 3, 10), Status = "Inactive" },
            new Employee { Id = 4, FirstName = "sodi", LastName = "varun", Email = "varun@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 2200000, JoinDate = new DateTime(2022, 10, 10), Status = "Active" },
            new Employee { Id = 5, FirstName = "paila", LastName = "trisha", Email = "trisha@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 1100000, JoinDate = new DateTime(2021, 10, 15), Status = "Active" },
            new Employee { Id = 6, FirstName = "boddu", LastName = "Srinu", Email = "srinu@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 1400000, JoinDate = new DateTime(2023, 11, 23), Status = "Active" },
            new Employee { Id = 7, FirstName = "neeli", LastName = "vaishnavi", Email = "neeli@company.com", Phone = "5698236010", Department = "Marketing", Designation = "Marketing Manager", Salary = 1300000, JoinDate = new DateTime(2024, 10, 28), Status = "Active" },
            new Employee { Id = 8, FirstName = "singam", LastName = "Priyanka", Email = "singam@company.com", Phone = "5698236010", Department = "Marketing", Designation = "Marketing Manager", Salary = 300000, JoinDate = new DateTime(2025, 2, 28), Status = "Active" },
            new Employee { Id = 9, FirstName = "bandi", LastName = "Venkat", Email = "venkat@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 570000, JoinDate = new DateTime(2022, 11, 15), Status = "Inactive" },
            new Employee { Id = 10, FirstName = "boddu", LastName = "madhu", Email = "madhu@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 2100000, JoinDate = new DateTime(2021, 9, 24), Status = "Active" },
            new Employee { Id = 11, FirstName = "umesh", LastName = "chanrs", Email = "umesh@company.com", Phone = "5698236010", Department = "Marketing", Designation = "Marketing Manager", Salary = 760000, JoinDate = new DateTime(2023, 3, 26), Status = "Active" },
            new Employee { Id = 12, FirstName = "Reddy", LastName = "Ramu", Email = "ramu@company.com", Phone = "5698236010", Department = "Engineering", Designation = "Software Engineer", Salary = 980000, JoinDate = new DateTime(2012, 7, 25), Status = "Active" },
            new Employee { Id = 13, FirstName = "Ranga", LastName = "varshini", Email = "ranga@company.com", Phone = "5698236010", Department = "HR", Designation = "HR Executive", Salary = 4200000, JoinDate = new DateTime(2018, 11, 5), Status = "Inactive" },
            new Employee { Id = 14, FirstName = "Palli", LastName = "Pakodi", Email = "pakodi@company.com", Phone = "5698236010", Department = "Marketing", Designation = "Marketing Manager", Salary = 2400000, JoinDate = new DateTime(2022, 1, 15), Status = "Active" },
            new Employee { Id = 15, FirstName = "Allu", LastName = "Arjun", Email = "arjun@company.com", Phone = "3201963142", Department = "HR", Designation = "HR Executive", Salary = 3200000, JoinDate = new DateTime(2022, 1, 15), Status = "Inactive" }
        );
    }
}
