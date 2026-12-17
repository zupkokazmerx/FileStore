using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FileStore.Models;

public partial class FilestoreContext : DbContext
{

    public FilestoreContext(DbContextOptions<FilestoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("files");

            entity.Property(e => e.Id).HasDefaultValueSql("'uuid()'");
            entity.Property(e => e.ContenType).HasColumnType("text");
            entity.Property(e => e.FileName).HasColumnType("text");
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("timestamp");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
