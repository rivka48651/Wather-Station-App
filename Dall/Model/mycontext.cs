using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Dal.Model;

public partial class mycontext : DbContext
{
    public mycontext()
    {
    }

    public mycontext(DbContextOptions<mycontext> options)
        : base(options)
    {
    }

    public virtual DbSet<Station> Stations { get; set; }

    public virtual DbSet<Summery> Summeries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=G:\\c#\\Meteorological_Service\\my_data_base.mdf;Integrated Security=True;Connect Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Station>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Station__3214EC07F7778099");

            entity.ToTable("Station");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Addres)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.City)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Owner)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Summery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Summery__3214EC07E4C43D07");

            entity.ToTable("Summery");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
