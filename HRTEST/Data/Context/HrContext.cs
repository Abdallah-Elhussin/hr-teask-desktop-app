using HRTEST.Models.Entity;
using System.Data.Entity;


namespace HRTEST.Data.Context
{
    public class HRContext : DbContext
    {
        
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<User> Users { get; set; }

        public HRContext() : base("name=HRContext")
        {
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasKey(e => e.Id);
            modelBuilder.Entity<Department>().HasKey(d => d.Id);
            modelBuilder.Entity<User>()
                .HasRequired(u => u.Employee)
                .WithMany() // or .WithOptional() depending on your Employee class
                .HasForeignKey(u => u.EmpID);

            base.OnModelCreating(modelBuilder);
        }

    }
}
