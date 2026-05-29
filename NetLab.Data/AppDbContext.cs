using Microsoft.EntityFrameworkCore;

namespace NetLab.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    public DbSet<DiagnosticStatus> DiagnosticStatuses => Set<DiagnosticStatus>();
    public DbSet<RepairStatus> RepairStatuses => Set<RepairStatus>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceModel> DeviceModels => Set<DeviceModel>();
    public DbSet<DeviceType> DeviceTypes => Set<DeviceType>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Master> Masters => Set<Master>();
    public DbSet<MasterAssignment> MasterAssignments => Set<MasterAssignment>();
    public DbSet<MasterAssignmentType> MasterAssignmentTypes => Set<MasterAssignmentType>();
    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<IssueStatus> IssueStatuses => Set<IssueStatus>();
    public DbSet<Operation> Operations => Set<Operation>();
    public DbSet<OperationType> OperationTypes => Set<OperationType>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<OrderHistoryLog> OrderHistoryLogs => Set<OrderHistoryLog>();

    [DbFunction("fn_GetRequiredAssignmentType", "dbo")]
    public static int? GetRequiredAssignmentType(int orderStatusId, int diagnosticStatusId, int repairStatusId)
    {
        throw new NotSupportedException("This method is for EF Core translation only.");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .ToTable(tb => tb.HasTrigger("trg_Order_OrderStatus_AfterUpdate"));

        modelBuilder.Entity<MasterAssignment>()
            .ToTable(tb => tb.HasTrigger("trg_EnsureSingleActiveAssignment"));

        modelBuilder.Entity<OrderHistoryLog>()
            .HasOne(ohl => ohl.Order)
            .WithMany()
            .HasForeignKey(ohl => ohl.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IssueStatus>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Id).ValueGeneratedNever();
            b.HasData(IssueStatus.All);
        });

        modelBuilder.Entity<MasterAssignmentType>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Id).ValueGeneratedNever();
            b.HasData(MasterAssignmentType.All);
        });

        modelBuilder.Entity<OrderStatus>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.Id).ValueGeneratedNever();
            b.HasData(OrderStatus.All);
        });

        modelBuilder.Entity<DiagnosticStatus>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.Id).ValueGeneratedNever();
            b.HasData(DiagnosticStatus.All);
        });

        modelBuilder.Entity<RepairStatus>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.Id).ValueGeneratedNever();
            b.HasData(RepairStatus.All);
        });

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Payment)
            .WithOne(p => p.Order)
            .HasForeignKey<Payment>(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MasterAssignment>()
            .HasOne(ma => ma.Order)
            .WithMany(o => o.MasterAssignments)
            .HasForeignKey(ma => ma.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Issue>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Issues)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Operation>()
            .HasOne(op => op.Issue)
            .WithMany(i => i.Operations)
            .HasForeignKey(op => op.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.OrderStatus)
            .WithMany()
            .HasForeignKey(o => o.OrderStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.DiagnosticStatus)
            .WithMany()
            .HasForeignKey(o => o.DiagnosticStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.RepairStatus)
            .WithMany()
            .HasForeignKey(o => o.RepairStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Device)
            .WithMany(d => d.Orders)
            .HasForeignKey(o => o.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}