using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Modelos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Gestor_Procesos;

public partial class BibliotecaContext : DbContext
{
    public BibliotecaContext()
    {
    }

    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Autor> Autores { get; set; }

    public virtual DbSet<Ejemplar> Ejemplares { get; set; }

    public virtual DbSet<Ejemplardisponible> Ejemplardisponibles { get; set; }

    public virtual DbSet<Libro> Libros { get; set; }

    public virtual DbSet<Prestamo> Prestamos { get; set; }

    public virtual DbSet<Socio> Socios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var section = config.GetSection("Componentes");

        var credentials = new MySqlConnectionStringBuilder
        {
            Server = section["servidor"],
            Port = uint.Parse(section["puerto"] ?? "3306"),
            Database = section["BBDD"],
            UserID = section["usuario"],
            Password = section["password"]
        }.ConnectionString;

        optionsBuilder.UseMySQL(credentials);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
        });

        modelBuilder.Entity<Ejemplar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.Libro).WithMany(p => p.Ejemplars)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ejemplar_libro");
        });

        modelBuilder.Entity<Ejemplardisponible>(entity =>
        {
            entity.ToView("ejemplardisponible");
        });

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.Autor).WithMany(p => p.Libros)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_libro_autor");
        });

        modelBuilder.Entity<Prestamo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.Ejemplar).WithMany(p => p.Prestamos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_prestamo_ejemplar");

            entity.HasOne(d => d.Socio).WithMany(p => p.Prestamos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_prestamo_socio");

            entity.Property(e => e.EjemplarActivo).ValueGeneratedOnAddOrUpdate();
        });

        modelBuilder.Entity<Socio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
