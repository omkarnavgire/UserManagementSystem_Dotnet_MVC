using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UserMangementSystem.Models;

public partial class UserManagementdbContext : DbContext
{
    public UserManagementdbContext()
    {
    }

    public UserManagementdbContext(DbContextOptions<UserManagementdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblAdmin> TblAdmins { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-UIR8F6U6\\SQLEXPRESS;Database=userManagementdb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblAdmin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PK__tblAdmin__719FE4880EB1095E");

            entity.ToTable("tblAdmin");

            entity.HasIndex(e => e.UserName, "UQ__tblAdmin__C9F28456EC4958D8").IsUnique();

            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__tblRoles__8AFACE1AE7FE1716");

            entity.ToTable("tblRoles");

            entity.HasIndex(e => e.RoleName, "UQ__tblRoles__8A2B616002067D2E").IsUnique();

            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__tblUsers__1788CC4C4ABE0C3B");

            entity.ToTable("tblUsers");

            entity.HasIndex(e => e.MobileNumber, "UQ__tblUsers__250375B162343C69").IsUnique();

            entity.HasIndex(e => e.EmailAddress, "UQ__tblUsers__49A14740320C669F").IsUnique();

            entity.Property(e => e.EmailAddress).HasMaxLength(150);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LocalAddress).HasMaxLength(500);
            entity.Property(e => e.MobileNumber).HasMaxLength(15);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.ProfilePhoto).HasMaxLength(255);
            entity.Property(e => e.RegistrationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.TblUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblUsers__RoleId__5070F446");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
