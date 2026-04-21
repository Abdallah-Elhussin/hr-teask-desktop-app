namespace HRTEST.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using HRTEST.Models.Entity;

    internal sealed class Configuration : DbMigrationsConfiguration<HRTEST.Data.Context.HRContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(HRTEST.Data.Context.HRContext context)
        {
            context.Departments.AddOrUpdate(
                d => d.Name,
                new Department { Name = "الموارد البشرية",  Location = "الطابق الأول"  },
                new Department { Name = "تقنية المعلومات",  Location = "الطابق الثاني" },
                new Department { Name = "المالية",          Location = "الطابق الثالث" },
                new Department { Name = "المبيعات",         Location = "الطابق الرابع" },
                new Department { Name = "خدمة العملاء",    Location = "الطابق الخامس" }
            );
            context.SaveChanges();

            var adminEmployee = new Employee
            {
                Name = "Admin",
                Email = "admin@hr.com",
                HireDate = new DateTime(2024, 1, 1),
                Salary = 0,
            };

            context.Employees.AddOrUpdate(e => e.Name, adminEmployee);
            context.SaveChanges();

            var savedEmp = context.Employees.First(e => e.Name == "Admin");

            context.Users.AddOrUpdate(
                u => u.UserName,
                new User
                {
                    UserName = "admin",
                    Password = "admin",
                    EmpID = savedEmp.Id,
                }
            );

            context.SaveChanges();
        }
    }
}
