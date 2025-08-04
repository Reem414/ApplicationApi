using ApplicationApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationApi.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<ApplicationApi.Models.Task> Tasks { get; set; }
        public virtual DbSet<EmployeeTask> EmployeeTasks { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeTask>()
                .HasKey(et => new { et.TaskId, et.EmployeeId });
            base.OnModelCreating(modelBuilder);
        }


    }
}
