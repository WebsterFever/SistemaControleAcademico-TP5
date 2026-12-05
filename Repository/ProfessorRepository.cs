using SistemaControleAcademico.Context;
using SistemaControleAcademico.Models;

namespace SistemaControleAcademico.Repository;

public class ProfessorRepository
{
    private readonly DatabaseContext? context;
    private readonly List<Professor> memoria = new();

    public ProfessorRepository() { }
    public ProfessorRepository(DatabaseContext context) => this.context = context;

    public void Criar(Professor entidade)
    {
        if (context is null) memoria.Add(entidade);
        else { context.Professores.Add(entidade); context.SaveChanges(); }
    }

    public Professor? ConsultarProfessor(int id) => context is null
        ? memoria.FirstOrDefault(e => e.IdProfessor == id)
        : context.Professores.Find(id);

    public List<Professor> ConsultarProfessores() => context is null
        ? memoria.ToList() : context.Professores.ToList();

    public List<Professor> ConsultarAtivos() => ConsultarProfessores().Where(e => !e.Excluido).ToList();

    public void Salvar() => context?.SaveChanges();

    public void Excluir(Professor entidade)
    {
        entidade.Excluir();
        Salvar();
    }
}
