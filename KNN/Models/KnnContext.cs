using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KNN.Models;

public partial class KnnContext : DbContext
{
    public KnnContext()
    {
    }

    public KnnContext(DbContextOptions<KnnContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Car> Cars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=ARSEN-DELL\\SQLEXPRESS;Database=KNN;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cars__3214EC070EA183F1");

            entity.Property(e => e.EngineVolume).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.FuelConsumption).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.TypeOfClass)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
