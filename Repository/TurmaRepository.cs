using Microsoft.EntityFrameworkCore;
using SistemaControleAcademico.Context;
using SistemaControleAcademico.Models;

namespace SistemaControleAcademico.Repository;

public class TurmaRepository
{
    private readonly DatabaseContext? context;
    private readonly List<Turma> memoria = new();

    public TurmaRepository() { }
    public TurmaRepository(DatabaseContext context) => this.context = context;

    private IQueryable<Turma> Consulta() => context is null
        ? memoria.AsQueryable()
        : context.Turmas.Include(t => t.Alunos).Include(t => t.Professor).Include(t => t.Disciplina);

    public void Criar(Turma turma)
    {
        if (context is null) memoria.Add(turma);
        else { context.Turmas.Add(turma); context.SaveChanges(); }
    }

    public Turma? ConsultarTurma(int id) => Consulta().FirstOrDefault(t => t.IdTurma == id);
    public List<Turma> ConsultarTurmas() => Consulta().ToList();
    public List<Turma> ConsultarTurmasDoAluno(int idAluno) =>
        Consulta().Where(t => t.Alunos.Any(a => a.IdAluno == idAluno)).ToList();
    public List<Turma> ConsultarTurmasDoProfessor(int idProfessor) =>
        Consulta().Where(t => t.IdProfessor == idProfessor).ToList();
    public List<Turma> ConsultarTurmasDaDisciplina(int idDisciplina) =>
        Consulta().Where(t => t.IdDisciplina == idDisciplina).ToList();

    public void Salvar() => context?.SaveChanges();

    public void Excluir(Turma turma)
    {
        if (turma.Aberta) throw new InvalidOperationException("Não é possível excluir uma turma aberta.");
        if (context is null) memoria.Remove(turma);
        else { context.Turmas.Remove(turma); context.SaveChanges(); }
    }
}
