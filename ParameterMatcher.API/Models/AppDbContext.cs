using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ParameterMatcher.API.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<KoveproParameter> KoveproParameters { get; set; }

    public virtual DbSet<Parameter> Parameters { get; set; }

    public virtual DbSet<Parametervariant> Parametervariants { get; set; }

    public virtual DbSet<Rawparameter> Rawparameters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=parameter.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KoveproParameter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("kovepro_parameter");

            entity.Property(e => e.Parameter).HasColumnName("parameter");
        });

        modelBuilder.Entity<Parameter>(entity =>
        {
            entity.ToTable("parameter");

            entity.HasIndex(e => e.Parametername, "IX_parameter_parametername").IsUnique();

            entity.Property(e => e.ParameterId).HasColumnName("parameter_id");
            entity.Property(e => e.Parametername).HasColumnName("parametername");
        });

        modelBuilder.Entity<Parametervariant>(entity =>
        {
            entity.ToTable("parametervariants");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AddedBy).HasColumnName("added_by");
            entity.Property(e => e.ParameterId).HasColumnName("parameter_id");
            entity.Property(e => e.VariantName).HasColumnName("variant_name");

            entity.HasOne(d => d.Parameter).WithMany(p => p.Parametervariants)
                .HasForeignKey(d => d.ParameterId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Rawparameter>(entity =>
        {
            entity.ToTable("rawparameter");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ParameterId).HasColumnName("parameter_id");
            entity.Property(e => e.ParameterName).HasColumnName("parameter_name");

            entity.HasOne(d => d.Parameter).WithMany(p => p.Rawparameters).HasForeignKey(d => d.ParameterId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
