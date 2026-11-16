using Microsoft.EntityFrameworkCore;
using Verle.Models;

namespace Verle.Data
{
    public class VerleContext : DbContext
    {
        public VerleContext(DbContextOptions<VerleContext> options)
            : base(options)
        {
        }

        public DbSet<Nomenclatura> Nomenclaturas =>
            Set<Nomenclatura>();
        public DbSet<NomenclaturaClass> NomenclaturaClasses =>
            Set<NomenclaturaClass>();
        public DbSet<Brand> Brands =>
            Set<Brand>();
        public DbSet<BrandGroup> BrandGroups =>
            Set<BrandGroup>();
        public DbSet<Counterpart> Counterparts =>
            Set<Counterpart>();
        public DbSet<CounterpartGroup> CounterpartGroups =>
            Set<CounterpartGroup>();
        public DbSet<CounterpartCounterpartGroupLink> CounterpartCounterpartGroupLinks =>
            Set<CounterpartCounterpartGroupLink>();
        public DbSet<SalesChannel> SalesChannels => 
            Set<SalesChannel>();
        public DbSet<CounterpartGroupSalesChannelLink> CounterpartGroupSalesChannelLinks =>
            Set<CounterpartGroupSalesChannelLink>();
        public DbSet<Sale> Sales =>
            Set<Sale>();
        public DbSet<Unit> Units =>
            Set<Unit>();
        public DbSet<Equipment> Equipments =>
            Set<Equipment>();
        public DbSet<Shift> Shifts => 
            Set<Shift>();
        public DbSet<LegalEntity> LegalEntities =>
            Set<LegalEntity>();
        public DbSet<OfficeLocation> OfficeLocations =>
            Set<OfficeLocation>();
        public DbSet<Department> Departments =>
            Set<Department>();
        public DbSet<Division> Divisions =>
            Set<Division>();
        public DbSet<Position> Positions => 
            Set<Position>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<ProductionOrder> ProductionOrders =>
            Set<ProductionOrder>();
        public DbSet<ProductionOrderExecution> ProductionOrderExecutions =>
            Set<ProductionOrderExecution>();
        public DbSet<ProductionSpecification> ProductionSpecifications =>
            Set<ProductionSpecification>();
        public DbSet<OrderStatus> OrderStatuses =>
            Set<OrderStatus>();
        public DbSet<ProductionUnit> ProductionUnits =>
            Set<ProductionUnit>();
        public DbSet<ExecutionStatus> ExecutionStatuses =>
            Set<ExecutionStatus>();
        public DbSet<ProductionOrderExecutionEvent> ProductionOrderExecutionEvents =>
            Set<ProductionOrderExecutionEvent>(); 
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Уникальные индексы с кастомными именами =====

            modelBuilder.Entity<Nomenclatura>()
                .HasIndex(x => x.Id1C)
                .IsUnique()
                .HasDatabaseName("ux_nomenclatura_id1c");

            modelBuilder.Entity<Counterpart>()
                .HasIndex(x => x.Id1C)
                .IsUnique()
                .HasDatabaseName("ux_counterpart_id1c");

            modelBuilder.Entity<ProductionOrder>()
                .HasIndex(x => x.Id1C)
                .IsUnique()
                .HasDatabaseName("UX_DripSemiproductOrders_id1C");

            modelBuilder.Entity<ProductionUnit>()
                .HasIndex(x => x.Name)
                .IsUnique()
                .HasDatabaseName("UX_productionUnits_name");

            modelBuilder.Entity<ExecutionStatus>()
                .HasIndex(x => x.Code)
                .IsUnique();

            modelBuilder.Entity<OrderStatus>()
                .HasIndex(x => x.Name)
                .IsUnique();

            // ===== Составные и обычные индексы =====

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasIndex(x => x.CounterpartId);
                entity.HasIndex(x => x.NomenclaturaId);
                entity.HasIndex(x => x.Date);

                entity.HasIndex(x => new
                {
                    x.CounterpartId1C,
                    x.Document,
                    x.NomenclaturaId1C
                })
                    .IsUnique()
                    .HasDatabaseName("UX_sales_counterpartId1C_document_nomenclaturaId1C");
            });

            modelBuilder.Entity<Division>()
                .HasIndex(x => new { x.DepartmentId, x.Name })
                .IsUnique()
                .HasDatabaseName("UX_Division_DepartmentId_Name");

            modelBuilder.Entity<Position>()
                .HasIndex(x => new { x.DivisionId, x.Name })
                .IsUnique()
                .HasDatabaseName("UX_Position_DivisionId_Name");

            modelBuilder.Entity<ProductionOrderExecutionEvent>()
                .HasIndex(x => new { x.OrderId, x.Id })
                .HasDatabaseName("IX_executionEvent_orderId_id");

            modelBuilder.Entity<ProductionSpecification>(entity =>
            {
                entity.HasIndex(x => x.NomenclaturaIdOutput)
                    .HasDatabaseName("IX_productionSpecifications_nomenclaturaIdOutput");

                entity.HasIndex(x => x.NomenclaturaIdInput)
                    .HasDatabaseName("IX_productionSpecifications_nomenclaturaIdInput");
            });

            // ===== Значения по умолчанию и точность =====

            modelBuilder.Entity<ProductionOrder>(entity =>
            {
                entity.Property(x => x.ShiftId).HasDefaultValue(1L);
                entity.Property(x => x.StatusId).HasDefaultValue(1L);
                entity.Property(x => x.Plan).HasPrecision(18, 3);
            });

            modelBuilder.Entity<ProductionOrderExecution>()
                .Property(x => x.Actual)
                .HasPrecision(18, 3);

            modelBuilder.Entity<ProductionSpecification>(entity =>
            {
                entity.Property(x => x.QuantityInput).HasPrecision(18, 6);
                entity.Property(x => x.QuantityOutput).HasPrecision(18, 6);
            });

            // ===== CHECK-ограничения (snake_case) =====

            modelBuilder.Entity<ProductionSpecification>(entity =>
            {
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_productionSpecifications_quantityInput_positive",
                        "quantity_input > 0");

                    t.HasCheckConstraint(
                        "CK_productionSpecifications_quantityOutput_positive",
                        "quantity_output > 0");
                });
            });

            // ===== Начальные данные =====

            modelBuilder.Entity<Shift>(entity =>
            {
                entity.HasData(
                    new Shift { Id = 1, Name = "день" },
                    new Shift { Id = 2, Name = "ночь" });
            });

            modelBuilder.Entity<ExecutionStatus>(entity =>
            {
                entity.HasData(
                    new ExecutionStatus
                    {
                        Id = ExecutionStatusIds.InProgress,
                        Code = "InProgress",
                        Name = "В работе"
                    },
                    new ExecutionStatus
                    {
                        Id = ExecutionStatusIds.Downtime,
                        Code = "Downtime",
                        Name = "Простой"
                    },
                    new ExecutionStatus
                    {
                        Id = ExecutionStatusIds.Finished,
                        Code = "Finished",
                        Name = "Выполнение завершено"
                    });
            });

            modelBuilder.Entity<ProductionUnit>(entity =>
            {
                entity.HasData(
                    new ProductionUnit { Id = 1, Name = "Обжарка" },
                    new ProductionUnit { Id = 2, Name = "Фасовка зерна (ручка)" },
                    new ProductionUnit { Id = 3, Name = "Фасовка зерна (СИА)" },
                    new ProductionUnit { Id = 4, Name = "ПФ капсулы" },
                    new ProductionUnit { Id = 5, Name = "ПФ Дрипы" },
                    new ProductionUnit { Id = 6, Name = "Сборка ГП" });
            });

            // ===== Поведение внешних ключей (OnDelete) =====

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasOne(x => x.Counterpart)
                    .WithMany()
                    .HasForeignKey(x => x.CounterpartId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Nomenclatura)
                    .WithMany()
                    .HasForeignKey(x => x.NomenclaturaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Equipment>()
                .HasOne(x => x.Unit)
                .WithMany()
                .HasForeignKey(x => x.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Division>()
                .HasOne(x => x.Department)
                .WithMany()
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Position>()
                .HasOne(x => x.Division)
                .WithMany()
                .HasForeignKey(x => x.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(x => x.Position)
                .WithMany()
                .HasForeignKey(x => x.PositionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductionOrder>(entity =>
            {
                entity.HasOne(x => x.Nomenclatura)
                    .WithMany()
                    .HasForeignKey(x => x.NomenclaturaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Shift)
                    .WithMany()
                    .HasForeignKey(x => x.ShiftId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Equipment)
                    .WithMany()
                    .HasForeignKey(x => x.EquipmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Status)
                    .WithMany()
                    .HasForeignKey(x => x.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProductionOrderExecution>()
                .HasOne(x => x.Order)
                .WithOne(x => x.Execution)
                .HasForeignKey<ProductionOrderExecution>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductionOrderExecutionEvent>(entity =>
            {
                entity.HasOne(x => x.Order)
                    .WithMany()
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.ExecutionStatus)
                    .WithMany()
                    .HasForeignKey(x => x.ExecutionStatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProductionSpecification>(entity =>
            {
                entity.HasOne(x => x.NomenclaturaOutput)
                    .WithMany()
                    .HasForeignKey(x => x.NomenclaturaIdOutput)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.NomenclaturaInput)
                    .WithMany()
                    .HasForeignKey(x => x.NomenclaturaIdInput)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Связи «один-к-одному» с PK = FK =====

            modelBuilder.Entity<NomenclaturaClass>()
                .HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Nomenclatura>(entity =>
            {
                entity.HasOne(x => x.NomenclaturaClass)
                    .WithMany()
                    .HasForeignKey(x => x.NomenclaturaClassId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Nomenclatura>(entity =>
            {
                entity.HasOne(x => x.Brand)
                    .WithMany()
                    .HasForeignKey(x => x.BrandId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CounterpartCounterpartGroupLink>(entity =>
            {
                entity.HasOne(x => x.Counterpart)
                    .WithOne(x => x.CounterpartGroupLink)
                    .HasForeignKey<CounterpartCounterpartGroupLink>(x => x.CounterpartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.CounterpartGroup)
                    .WithMany(x => x.CounterpartLinks)
                    .HasForeignKey(x => x.CounterpartGroupId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CounterpartGroupSalesChannelLink>(entity =>
            {
                entity.HasOne(x => x.CounterpartGroup)
                    .WithOne(x => x.SalesChannelLink)
                    .HasForeignKey<CounterpartGroupSalesChannelLink>(x => x.CounterpartGroupId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.SalesChannel)
                    .WithMany(x => x.CounterpartGroupLinks)
                    .HasForeignKey(x => x.SalesChannelId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}