using Microsoft.EntityFrameworkCore;
using SistemaControleAcademico.Models;

namespace SistemaControleAcademico.Context;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Professor> Professores => Set<Professor>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<Turma> Turmas => Set<Turma>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>().HasKey(a => a.IdAluno);
        modelBuilder.Entity<Professor>().HasKey(p => p.IdProfessor);
        modelBuilder.Entity<Disciplina>().HasKey(d => d.IdDisciplina);
        modelBuilder.Entity<Turma>().HasKey(t => t.IdTurma);
        modelBuilder.Entity<Aluno>().Property(a => a.IdAluno).ValueGeneratedNever();
        modelBuilder.Entity<Professor>().Property(p => p.IdProfessor).ValueGeneratedNever();
        modelBuilder.Entity<Disciplina>().Property(d => d.IdDisciplina).ValueGeneratedNever();
        modelBuilder.Entity<Turma>().Property(t => t.IdTurma).ValueGeneratedNever();

        modelBuilder.Entity<Turma>().HasOne(t => t.Professor).WithMany()
            .HasForeignKey(t => t.IdProfessor).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Turma>().HasOne(t => t.Disciplina).WithMany()
            .HasForeignKey(t => t.IdDisciplina).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Turma>().HasMany(t => t.Alunos).WithMany()
            .UsingEntity("Matriculas");
        modelBuilder.Entity<Turma>().Navigation(t => t.Alunos)
            .HasField("alunos").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
