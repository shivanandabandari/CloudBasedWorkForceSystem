using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<GradeMaster> GradeMasters { get; set; }
        public DbSet<UserMaster> UserMasters { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Grade Master — M1 through M7

            modelBuilder.Entity<Employee>()
                .Property(e => e.EmpId)
                .ValueGeneratedNever(); 

            modelBuilder.Entity<Department>().Property(d => d.DeptId).ValueGeneratedNever();
            modelBuilder.Entity<GradeMaster>().Property(d => d.GradeCode).ValueGeneratedNever();
        }

    }
}
