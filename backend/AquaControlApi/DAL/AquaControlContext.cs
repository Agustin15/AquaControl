using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;

namespace DAL;

public partial class AquaControlContext : DbContext
{
    public AquaControlContext()
    {
    }

    public AquaControlContext(DbContextOptions<AquaControlContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<AlertUser> AlertsUsers { get; set; }

    public virtual DbSet<CropType> CropsTypes { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<HumidityPlantationLog> HumidityPlantationLogs { get; set; }

    public virtual DbSet<Plantation> Plantations { get; set; }

    public virtual DbSet<Tank> Tanks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDeviceToken> UserDevicesTokens { get; set; }

    public virtual DbSet<UserDevice> UsersDevices { get; set; }

    public virtual DbSet<WaterPlantationLog> WaterPlantationLogs { get; set; }

    public virtual DbSet<WaterTankLog> WaterTankLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=AquaControl;Integrated Security=True;TrustServerCertificate=true;");
    //To protect potentially sensitive information in your connection string, 
    //you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuratio


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Alerts__3213E83FDDD5AD0C");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DatetimeAlert)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetimeAlert");
            entity.Property(e => e.IdDevice)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.Message)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("message");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.Device).WithMany().HasForeignKey(d => d.IdDevice);
            entity.HasMany(d => d.AlertUsers).WithOne().HasForeignKey(d => d.IdAlert);
        });

        modelBuilder.Entity<AlertUser>(entity =>
        {
            entity.HasKey(e => new { e.IdAlert, e.IdUser }).HasName("PK__Alerts_U__C32A544A8DB4CAEC");

            entity.Property(e => e.IdAlert).HasColumnName("idAlert");
            entity.Property(e => e.IdUser).HasColumnName("idUser");
            entity.Property(e => e.Seen).HasColumnName("seen");

            entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.IdUser);

        });

        modelBuilder.Entity<CropType>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__CropsTyp__72E12F1A8AA5E8AF");

            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.HumidityMax).HasColumnName("humidityMax");
            entity.Property(e => e.HumidityMin).HasColumnName("humidityMin");
            entity.Property(e => e.Image)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("image");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Devices__FB43DB048BE39C27");

            entity.Property(e => e.Id)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.Created)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created");
            entity.Property(e => e.PlaceName)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("placeName");

            entity.HasMany(d => d.UsersDevice).WithOne().HasForeignKey(d => d.IdDevice);
        });

        modelBuilder.Entity<HumidityPlantationLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Humidity__3213E83F9B2292BE");

            entity.HasIndex(e => new { e.IdPlantation, e.IdDevice }, "IX_HumidityPlantationLogs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DatetimeLog)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetimeLog");
            entity.Property(e => e.IdDevice)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.IdPlantation).HasColumnName("idPlantation");
            entity.Property(e => e.Percentege).HasColumnName("percentege");


            entity.HasOne(d => d.Plantation).WithMany().HasForeignKey(d => new { d.IdPlantation, d.IdDevice });

        });

        modelBuilder.Entity<Plantation>(entity =>
        {
            entity.HasKey(e => new
            {
                e.Id,
                e.IdDevice
            }).HasName("PK__Plantati__6DA7D58F16BD4A02");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdDevice)
                            .HasMaxLength(25)
                            .IsUnicode(false)
                            .HasColumnName("idDevice");
            entity.Property(e => e.AmountPlants).HasColumnName("amountPlants");
            entity.Property(e => e.HumidityMax).HasColumnName("humidityMax");
            entity.Property(e => e.HumidityMin).HasColumnName("humidityMin");
            entity.Property(e => e.Image)
                            .HasMaxLength(100)
                            .IsUnicode(false)
                            .HasColumnName("image");
            entity.Property(e => e.Indoor).HasColumnName("indoor");
            entity.Property(e => e.CropName)
                            .HasMaxLength(30)
                            .IsUnicode(false)
                            .HasColumnName("type");

            entity.HasOne(d => d.Device).WithMany().HasForeignKey(d => d.IdDevice);

            entity.HasOne(d => d.CropType).WithMany().HasForeignKey(d => d.CropName);
        });

        modelBuilder.Entity<Tank>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.IdDevice }).HasName("PK__Tanks__6DA7D58F79558715");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdDevice)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.Height)
                .HasColumnType("decimal(4, 1)")
                .HasColumnName("height");

            entity.HasOne(d => d.Device).WithMany().HasForeignKey(d => d.IdDevice);

        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83F8508AD2A");

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E6164B100065F").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC5723621E3CF").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Joined)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("joined");
            entity.Property(e => e.Password)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("username");

        });

        modelBuilder.Entity<UserDeviceToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserDevi__65DA88BC60BE92D3");

            entity.HasIndex(e => e.IdUser, "IX_UserDevicesTokens");

            entity.HasIndex(e => e.Token, "UQ__UserDevi__CA90DA7AAA104468").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("idUserDevice");

            entity.Property(e => e.IdUser)
                .HasColumnName("idUser");

            entity.Property(e => e.Created)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created");
            entity.Property(e => e.IdUser).HasColumnName("idUser");
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("lastModified");
            entity.Property(e => e.Token)
                .HasMaxLength(300)
                .HasColumnName("token");

            entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.IdUser);
        });

        modelBuilder.Entity<UserDevice>(entity =>
        {
            entity.HasKey(e => new { e.IdDevice, e.IdUser }).HasName("PK__Users_De__C832A79C36032556");

            entity.Property(e => e.IdDevice)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.IdUser).HasColumnName("idUser");
            entity.Property(e => e.Joined)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("joined");
            entity.Property(e => e.Role)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("role");

            entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.IdUser);
        });

        modelBuilder.Entity<WaterPlantationLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__WaterPla__3213E83F79447733");

            entity.HasIndex(e => new { e.IdTank, e.IdPlantation, e.IdDevice }, "IX_WaterPlantationLogs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DatetimeEnd)
                .HasColumnType("datetime")
                .HasColumnName("datetimeEnd");
            entity.Property(e => e.DatetimeStart)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetimeStart");
            entity.Property(e => e.HumidityAfter).HasColumnName("humidityAfter");
            entity.Property(e => e.HumidityBefore).HasColumnName("humidityBefore");
            entity.Property(e => e.IdDevice)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.IdPlantation).HasColumnName("idPlantation");
            entity.Property(e => e.IdTank).HasColumnName("idTank");
            entity.Property(e => e.LevelTankAfter)
                .HasColumnType("decimal(4, 1)")
                .HasColumnName("levelTankAfter");
            entity.Property(e => e.LevelTankBefore)
                .HasColumnType("decimal(4, 1)")
                .HasColumnName("levelTankBefore");
            entity.Property(e => e.State)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.Plantation).WithMany().HasForeignKey(d => new { d.IdPlantation, d.IdDevice });

            entity.HasOne(d => d.Tank).WithMany().HasForeignKey(d => new { d.IdTank, d.IdDevice });
        });

        modelBuilder.Entity<WaterTankLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__WaterTan__3213E83F2A9D7471");

            entity.HasIndex(e => new { e.IdTank, e.IdDevice }, "IX_WaterTankLogs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DatetimeLog)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetimeLog");
            entity.Property(e => e.IdDevice)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("idDevice");
            entity.Property(e => e.IdTank).HasColumnName("idTank");
            entity.Property(e => e.Percentege)
                .HasColumnType("decimal(4, 1)")
                .HasColumnName("percentege");

            entity.HasOne(d => d.Tank).WithMany().HasForeignKey(d => new { d.IdTank, d.IdDevice });
        });

        OnModelCreatingPartial(modelBuilder);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
