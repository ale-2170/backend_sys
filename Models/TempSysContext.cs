using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace backend_sys.Models;

public partial class TempSysContext : DbContext
{
    public TempSysContext()
    {
    }

    public TempSysContext(DbContextOptions<TempSysContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Snapshot> Snapshots { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Snapshot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Sanpshot");

            entity.ToTable("Snapshot");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaHora)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HumedadPorcentaje).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Temperatura).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IdUsuarios");

            entity.ToTable("USUARIOS");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Contraseña)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.IsAdmin).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
