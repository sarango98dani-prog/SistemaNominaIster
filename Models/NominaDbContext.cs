using Microsoft.EntityFrameworkCore;

public class NominaDbContext : DbContext
{
    public NominaDbContext(DbContextOptions<NominaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<DeptEmp> DeptEmps { get; set; }
    public DbSet<DeptManager> DeptManagers { get; set; }
    public DbSet<Title> Titles { get; set; }
    public DbSet<Salary> Salaries { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<LogAuditoriaSalarios> LogAuditoriaSalarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // DeptEmp: Composite Key
        modelBuilder.Entity<DeptEmp>()
            .HasKey(de => new { de.EmpNo, de.DeptNo });

        modelBuilder.Entity<DeptEmp>()
            .HasOne(de => de.Employee)
            .WithMany(e => e.DeptEmps)
            .HasForeignKey(de => de.EmpNo);

        modelBuilder.Entity<DeptEmp>()
            .HasOne(de => de.Department)
            .WithMany(d => d.DeptEmps)
            .HasForeignKey(de => de.DeptNo);

        // DeptManager: Composite Key
        modelBuilder.Entity<DeptManager>()
            .HasKey(dm => new { dm.EmpNo, dm.DeptNo });

        modelBuilder.Entity<DeptManager>()
            .HasOne(dm => dm.Employee)
            .WithMany(e => e.DeptManagers)
            .HasForeignKey(dm => dm.EmpNo);

        modelBuilder.Entity<DeptManager>()
            .HasOne(dm => dm.Department)
            .WithMany(d => d.DeptManagers)
            .HasForeignKey(dm => dm.DeptNo);

        // Title: EmpNo as PK
        modelBuilder.Entity<Title>()
            .HasKey(t => new { t.EmpNo, t.TitleName, t.FromDate });

        modelBuilder.Entity<Title>()
            .HasOne(t => t.Employee)
            .WithMany(e => e.Titles)
            .HasForeignKey(t => t.EmpNo);

        // Salary: EmpNo as PK
        modelBuilder.Entity<Salary>()
            .HasKey(s => new { s.EmpNo, s.FromDate });

        modelBuilder.Entity<Salary>()
            .HasOne(s => s.Employee)
            .WithMany(e => e.Salaries)
            .HasForeignKey(s => s.EmpNo);

        // User: EmpNo as PK
        modelBuilder.Entity<User>()
            .HasKey(u => u.EmpNo);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Employee)
            .WithMany()
            .HasForeignKey(u => u.EmpNo);

        // LogAuditoriaSalarios: FK to Employee
        modelBuilder.Entity<LogAuditoriaSalarios>()
            .HasOne(l => l.Employee)
            .WithMany()
            .HasForeignKey(l => l.EmpNo);

        base.OnModelCreating(modelBuilder);
    }
}using Microsoft.EntityFrameworkCore;

public class NominaDbContext : DbContext
{
    public NominaDbContext(DbContextOptions<NominaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<DeptEmp> DeptEmps { get; set; }
    public DbSet<DeptManager> DeptManagers { get; set; }
    public DbSet<Title> Titles { get; set; }
    public DbSet<Salary> Salaries { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<LogAuditoriaSalarios> LogAuditoriaSalarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // DeptEmp: Composite Key
        modelBuilder.Entity<DeptEmp>()
            .HasKey(de => new { de.EmpNo, de.DeptNo });

        modelBuilder.Entity<DeptEmp>()
            .HasOne(de => de.Employee)
            .WithMany(e => e.DeptEmps)
            .HasForeignKey(de => de.EmpNo);

        modelBuilder.Entity<DeptEmp>()
            .HasOne(de => de.Department)
            .WithMany(d => d.DeptEmps)
            .HasForeignKey(de => de.DeptNo);

        // DeptManager: Composite Key
        modelBuilder.Entity<DeptManager>()
            .HasKey(dm => new { dm.EmpNo, dm.DeptNo });

        modelBuilder.Entity<DeptManager>()
            .HasOne(dm => dm.Employee)
            .WithMany(e => e.DeptManagers)
            .HasForeignKey(dm => dm.EmpNo);

        modelBuilder.Entity<DeptManager>()
            .HasOne(dm => dm.Department)
            .WithMany(d => d.DeptManagers)
            .HasForeignKey(dm => dm.DeptNo);

        // Title: EmpNo as PK
        modelBuilder.Entity<Title>()
            .HasKey(t => new { t.EmpNo, t.TitleName, t.FromDate });

        modelBuilder.Entity<Title>()
            .HasOne(t => t.Employee)
            .WithMany(e => e.Titles)
            .HasForeignKey(t => t.EmpNo);

        // Salary: EmpNo as PK
        modelBuilder.Entity<Salary>()
            .HasKey(s => new { s.EmpNo, s.FromDate });

        modelBuilder.Entity<Salary>()
            .HasOne(s => s.Employee)
            .WithMany(e => e.Salaries)
            .HasForeignKey(s => s.EmpNo);

        // User: EmpNo as PK
        modelBuilder.Entity<User>()
            .HasKey(u => u.EmpNo);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Employee)
            .WithMany()
            .HasForeignKey(u => u.EmpNo);

        // LogAuditoriaSalarios: FK to Employee
        modelBuilder.Entity<LogAuditoriaSalarios>()
            .HasOne(l => l.Employee)
            .WithMany()
            .HasForeignKey(l => l.EmpNo);

        base.OnModelCreating(modelBuilder);
    }
}