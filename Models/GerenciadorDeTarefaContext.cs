using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasAPI.Models;

public partial class GerenciadorDeTarefaContext : DbContext
{
    public GerenciadorDeTarefaContext()
    {
    }

    public GerenciadorDeTarefaContext(DbContextOptions<GerenciadorDeTarefaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tarefa> Tarefas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-PDQC31S;Database=GerenciadorDeTarefa;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.HasKey(e => e.Idtipo).HasName("PK__Tarefa__BEB088A6D510782D");

            entity.ToTable("Tarefa");

            entity.Property(e => e.Idtipo).HasColumnName("IDTipo");
            entity.Property(e => e.DataCriacao).HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StatusTarefa)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Título)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
