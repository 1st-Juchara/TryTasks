using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using DataAccess.Models.Auth;
using DataAccess.Models.Drivers;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccess;
public class AppContext(DbContextOptions<AppContext> options) : DbContext(options)
{
	// Данную коллекцию проецируем на базу данных
	public DbSet<Account> Accounts { get; set; }
	public DbSet<Role> Roles { get; set; }
	public DbSet<Driver> Drivers { get; set; }
	public DbSet<DriverStatistic> DriverStatistic { get; set; }
	public DbSet<DriverState> DriverStates { get; set; }
	public DbSet<Crossroad> Crossroads { get; set; }
	public DbSet<Facility> Facilities { get; set; }
	public DbSet<Road> Roads { get; set; }
	public DbSet<TaskType> TaskTypes { get; set; }
	public DbSet<WorkTask> Tasks { get; set; }

	// Переопрделение данного метода нужно для настройки модели БД
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Account>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.UserName).HasMaxLength(128);
			entity.HasIndex(x => x.UserName).IsUnique();
			entity.Property(x => x.RoleId).IsRequired();

			entity
			.HasOne(a => a.Role)
			.WithMany(n => n.Accounts)
			.HasForeignKey(a => a.RoleId)
			.IsRequired();
		});

		modelBuilder.Entity<Role>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.Name).HasMaxLength(32);
		});

		modelBuilder.Entity<Driver>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();

			entity
			.HasOne(a => a.Account)
			.WithMany(n => n.Drivers)
			.HasForeignKey(a => a.AccountId)
			.IsRequired()
			.OnDelete(DeleteBehavior.Cascade);
			entity
			.HasOne(a => a.State)
			.WithMany(n => n.Drivers)
			.HasForeignKey(a => a.StateId)
			.IsRequired();
			entity
			.HasOne(a => a.Crossroad)
			.WithMany(n => n.Drivers)
			.HasForeignKey(a => a.CrossroadId)
			.IsRequired();
			entity
			.HasOne(a => a.Statistic)
			.WithOne(b => b.Driver)
			.HasForeignKey<DriverStatistic>(b => b.DriverId)
			.IsRequired();
		});

		modelBuilder.Entity<DriverState>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.Name).HasMaxLength(32);
		});

		modelBuilder.Entity<DriverStatistic>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
		});

		modelBuilder.Entity<Crossroad>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.Coords).HasMaxLength(256);
		});

		modelBuilder.Entity<Facility>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.Name).HasMaxLength(128);
			entity.Property(x => x.Description).HasMaxLength(128);

			entity
			.HasOne(a => a.Crossroad)
			.WithMany(n => n.Facilities)
			.HasForeignKey(a => a.CrossroadId)
			.IsRequired();
		});

		modelBuilder.Entity<Road>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			
			entity
			.HasOne(a => a.CrossroadA)
			.WithMany(n => n.RoadsAsA)
			.HasForeignKey(a => a.CrossroadAId)
			.IsRequired();
			entity
			.HasOne(a => a.CrossroadB)
			.WithMany(n => n.RoadsAsB)
			.HasForeignKey(a => a.CrossroadBId)
			.IsRequired();
		});

		modelBuilder.Entity<TaskType>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.Name).HasMaxLength(32);
		});

		modelBuilder.Entity<WorkTask>(entity => {
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();

			entity
			.HasOne(a => a.Driver)
			.WithMany(n => n.WorkTasks)
			.HasForeignKey(a => a.DriverId)
			.IsRequired();
			entity
			.HasOne(a => a.Type)
			.WithMany(n => n.WorkTasks)
			.HasForeignKey(a => a.TypeId)
			.IsRequired();
			entity
			.HasOne(a => a.FacilityFrom)
			.WithMany(n => n.WorkTasksFrom)
			.HasForeignKey(a => a.FacilityFromId)
			.IsRequired();
			entity
			.HasOne(a => a.FacilityTo)
			.WithMany(n => n.WorkTasksTo)
			.HasForeignKey(a => a.FacilityToId)
			.IsRequired();
		});

		base.OnModelCreating(modelBuilder);
	}

}

