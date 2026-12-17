using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EF2.Models;

public partial class Block3Context : DbContext
{
    public Block3Context()
    {
    }

    public Block3Context(DbContextOptions<Block3Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Filme> Filmes { get; set; }

    public virtual DbSet<Schauspieler> Schauspielers { get; set; }

    public virtual DbSet<SchauspielerFilme> SchauspielerFilmes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=block3;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Filme>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Filme__3214EC07412EEB57");

            entity.ToTable("Filme");

            entity.Property(e => e.FilmName).HasMaxLength(50);

            entity.Property(e => e.Erscheinungsjahr).HasColumnType("smallint");
            entity.Property(e => e.Genre).HasMaxLength(50);
        });

        modelBuilder.Entity<Schauspieler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schauspi__3214EC0779EDDE82");

            entity.ToTable("Schauspieler");

            entity.Property(e => e.Nachname).HasMaxLength(50);
            entity.Property(e => e.Vorname).HasMaxLength(50);
        });

        modelBuilder.Entity<SchauspielerFilme>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schauspi__3214EC072CE34D28");

            entity.ToTable("Schauspieler_Filme");

            entity.Property(e => e.FilmId).HasColumnName("film_id");
            entity.Property(e => e.SchauspielerId).HasColumnName("schauspieler_id");

            entity.HasOne(d => d.Film).WithMany(p => p.SchauspielerFilmes)
                .HasForeignKey(d => d.FilmId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schauspie__film___49C3F6B7");

            entity.HasOne(d => d.Schauspieler).WithMany(p => p.SchauspielerFilmes)
                .HasForeignKey(d => d.SchauspielerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schauspie__schau__48CFD27E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
