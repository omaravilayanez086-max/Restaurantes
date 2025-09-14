using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DL;

public partial class RestauranteContext : DbContext
{
    public RestauranteContext()
    {
    }

    public RestauranteContext(DbContextOptions<RestauranteContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Restaurante> Restaurantes { get; set; }
    public virtual DbSet<RestauranteGetallSP> RestauranteGetallSP { get; set; }
    public virtual DbSet<RestauranteAdd> RestauranteAdd { get; set; }
    public virtual DbSet<RestauranteDelete> RestauranteDelete { get; set; }
    public virtual DbSet<RestauranteUpdate> RestauranteUpdate { get; set; }
    public virtual DbSet<RestauranteGetById> RestauranteGetById { get; set; }

  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RestauranteGetallSP>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<RestauranteAdd>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<RestauranteDelete>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<RestauranteUpdate>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<RestauranteGetById>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<Restaurante>(entity =>
        {
            entity.HasKey(e => e.IdRestaurante).HasName("PK__Restaura__29CE64FA67107D58");

            entity.ToTable("Restaurante");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Slogan)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
