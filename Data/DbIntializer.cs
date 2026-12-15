using System.Data;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Helpers;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Data
{
    public class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Ensure database & tables are created
            context.Database.EnsureCreated();
            //SeedRoles(context);
            SeedAdminUser(context);
        }



        // ✅ Step 2: Seed Default Admin User
        private static void SeedAdminUser(AppDbContext context)
        {
            if (context.UserMasters.Any(e => e.UserName == "Admin"))
                return;

            var admin = new UserMaster
            {
                UserId = "AM001",
                UserName = "Admin",
                UserType = "Admin"
            };
            // ✅ Password is hashed before saving
            admin.UserPassword = PasswordHelper.HashPassword(admin!, "Admin@123");
            context.UserMasters.Add(admin);

            var m1 = new GradeMaster { GradeCode = "M1", Description = "Associate", MinSalary = 20000, MaxSalary = 35000 };
            var m2 = new GradeMaster { GradeCode = "M2", Description = "Executive", MinSalary = 35000, MaxSalary = 50000 };
            var m3 = new GradeMaster { GradeCode = "M3", Description = "Senior Executive", MinSalary = 50000, MaxSalary = 70000 };
            var m4 = new GradeMaster { GradeCode = "M4", Description = "Manager", MinSalary = 70000, MaxSalary = 95000 };
            var m5 = new GradeMaster { GradeCode = "M5", Description = "Senior Manager", MinSalary = 95000, MaxSalary = 130000 };
            var m6 = new GradeMaster { GradeCode = "M6", Description = "Director", MinSalary = 130000, MaxSalary = 180000 };
            var m7 = new GradeMaster { GradeCode = "M7", Description = "VP", MinSalary = 180000, MaxSalary = 300000 };

            context.GradeMasters.Add(m1);
            context.GradeMasters.Add(m2);
            context.GradeMasters.Add(m3);
            context.GradeMasters.Add(m4);
            context.GradeMasters.Add(m5);
            context.GradeMasters.Add(m6);
            context.GradeMasters.Add(m7);

            context.SaveChanges();
        }
    }
}
