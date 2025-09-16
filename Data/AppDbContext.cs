using BudgetPlaner.Entities;
using Microsoft.EntityFrameworkCore;

namespace BudgetPlaner.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<BudgetPlan> BudgetPlans => Set<BudgetPlan>();
        public DbSet<PlanStatus> PlanStatuses => Set<PlanStatus>();
        public DbSet<MonthLkp> Months => Set<MonthLkp>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            // --- Project ---
            b.Entity<Project>(e =>
            {
                e.HasKey(x => x.ProjectId);
                e.Property(x => x.Code).HasColumnType("varchar(32)");
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // --- Employee ---
            b.Entity<Employee>(e =>
            {
                e.HasKey(x => x.EmployeeId);
                e.Property(x => x.EmployeeCode).HasColumnType("varchar(32)");
                e.HasIndex(x => x.EmployeeCode).IsUnique();
                e.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // --- PlanStatus ---
            b.Entity<PlanStatus>(e =>
            {
                e.HasKey(x => x.StatusId);
                e.Property(x => x.Name).HasColumnType("varchar(20)");

            });

            // --- Month Lookup ---
            b.Entity<MonthLkp>(e =>
            {
                e.HasKey(x => x.MonthId);
                e.Property(x => x.Name).HasColumnType("varchar(9)");
            });

            // --- BudgetPlan ---
            b.Entity<BudgetPlan>(e =>
            {
                e.HasKey(x => x.BudgetPlanId);
                e.Property(x => x.RowVersion).IsRowVersion();

                // explicitly define decimals
                e.Property(x => x.BudgetAllocated).HasColumnType("decimal(18,2)");
                e.Property(x => x.HoursPlanned).HasColumnType("decimal(9,2)");

                e.HasIndex(x => new { x.ProjectId, x.EmployeeId, x.Year, x.MonthId })
                    .IsUnique();
            });

            b.Entity<User>(e =>
            {
                e.HasKey(x => x.Username);
                e.Property(x => x.Username).HasColumnType("varchar(50)").IsRequired();
                e.Property(x => x.PasswordHash).HasColumnType("varchar(256)").IsRequired();
                e.Property(x => x.Role).HasColumnType("varchar(20)").IsRequired();
            });
        }




    }
}
