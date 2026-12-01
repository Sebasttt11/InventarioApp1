using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PruebaInventario.Data.Models;

public partial class SistemaInventarioEscolarDbContext : DbContext
{
    public SistemaInventarioEscolarDbContext()
    {
    }

    public SistemaInventarioEscolarDbContext(DbContextOptions<SistemaInventarioEscolarDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Equipos> Equipos { get; set; }

    public virtual DbSet<EquiposStaging> EquiposStaging { get; set; }

    public virtual DbSet<TiposEquipo> TiposEquipo { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-DH2DE1J;Database=SistemaInventarioEscolarDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Equipos__3214EC074E73A487");

            entity.HasIndex(e => e.NumeroInventario, "UQ__Equipos__6C2DC59C5BCB6731").IsUnique();

            entity.Property(e => e.Departamento).HasMaxLength(100);
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValue("Activo");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Marca).HasMaxLength(50);
            entity.Property(e => e.Modelo).HasMaxLength(50);
            entity.Property(e => e.MotivoBaja).HasMaxLength(300);
            entity.Property(e => e.NumeroInventario).HasMaxLength(50);
            entity.Property(e => e.NumeroSerie).HasMaxLength(50);
            entity.Property(e => e.Observaciones).HasMaxLength(300);
            entity.Property(e => e.Responsable).HasMaxLength(100);
            entity.Property(e => e.Ubicacion).HasMaxLength(100);

            entity.HasOne(d => d.RegistradoPor).WithMany(p => p.Equipos)
                .HasForeignKey(d => d.RegistradoPorId)
                .HasConstraintName("FK__Equipos__Registr__6754599E");

            entity.HasOne(d => d.TipoEquipo).WithMany(p => p.Equipos)
                .HasForeignKey(d => d.TipoEquipoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Equipos__TipoEqu__6477ECF3");
        });

        modelBuilder.Entity<EquiposStaging>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("equipos_staging");

            entity.Property(e => e.Departamento)
                .HasMaxLength(100)
                .HasColumnName("departamento");
            entity.Property(e => e.Equipo)
                .HasMaxLength(50)
                .HasColumnName("equipo");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasColumnName("estado");
            entity.Property(e => e.FechaBaja)
                .HasMaxLength(1)
                .HasColumnName("fecha_baja");
            entity.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .HasColumnName("marca");
            entity.Property(e => e.Modelo)
                .HasMaxLength(50)
                .HasColumnName("modelo");
            entity.Property(e => e.MotivoBaja)
                .HasMaxLength(1)
                .HasColumnName("motivo_baja");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.NumeroInventario)
                .HasMaxLength(50)
                .HasColumnName("numero_inventario");
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(50)
                .HasColumnName("numero_serie");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1)
                .HasColumnName("observaciones");
            entity.Property(e => e.Revisar)
                .HasMaxLength(1)
                .HasColumnName("revisar");
            entity.Property(e => e.Revisar2)
                .HasMaxLength(1)
                .HasColumnName("revisar2");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(1)
                .HasColumnName("ubicacion");
        });

        modelBuilder.Entity<TiposEquipo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TiposEqu__3214EC07CA09EFF2");

            entity.HasIndex(e => e.Nombre, "UQ__TiposEqu__75E3EFCF0DCF2E78").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC0720BBB40D");

            entity.HasIndex(e => e.NombreUsuario, "UQ__Usuarios__6B0F5AE06546F2F2").IsUnique();

            entity.Property(e => e.NombreUsuario).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.Rol).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
