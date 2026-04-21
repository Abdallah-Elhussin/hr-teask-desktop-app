using HRTEST.Data.Context;
using HRTEST.Models.Entity;

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRTEST.Services
{
    public static class EMPservices
    {
        public static List<Department> GetAllDepartments()
        {
            using (var context = new HRContext())
                return context.Departments.ToList();
        }

        public static List<Employee> GetAl()
        {
            using (var context = new HRContext())
                return context.Employees.Include(e => e.Department).ToList();
        }

        public static Employee GetbyID(int id)
        {
            using (var context = new HRContext())
                return context.Employees.FirstOrDefault(x => x.Id == id);
        }

        public static void Add(Employee emp)
        {
            using (var context = new HRContext())
            {
                context.Employees.Add(emp);
                context.SaveChanges();
            }
        }

        public static void Update(Employee emp)
        {
            using (var context = new HRContext())
            {
                var existingEmp = context.Employees.Find(emp.Id);
                if (existingEmp == null) return;

                existingEmp.Name        = emp.Name;
                existingEmp.PhoneNumber = emp.PhoneNumber;
                existingEmp.HireDate    = emp.HireDate;
                existingEmp.Salary      = emp.Salary;
                existingEmp.DeptID      = emp.DeptID;
                context.SaveChanges();
            }
        }

        public static void Delete(int id)
        {
            using (var context = new HRContext())
            {
                var emp = context.Employees.Find(id);
                if (emp == null)
                {
                    MessageBox.Show("يرجى التأكد من البيانات");
                    return;
                }
                context.Employees.Remove(emp);
                context.SaveChanges();
            }
        }
    }
}
