using SistemaControleAcademico.Context;
using SistemaControleAcademico.Models;

namespace SistemaControleAcademico.Repository;

public class DisciplinaRepository
{
    private readonly DatabaseContext? context;
    private readonly List<Disciplina> memoria = new();

    public DisciplinaRepository() { }
    public DisciplinaRepository(DatabaseContext context) => this.context = context;

    public void Criar(Disciplina entidade)
    {
        if (context is null) memoria.Add(entidade);
        else { context.Disciplinas.Add(entidade); context.SaveChanges(); }
    }

    public Disciplina? ConsultarDisciplina(int id) => context is null
        ? memoria.FirstOrDefault(e => e.IdDisciplina == id)
        : context.Disciplinas.Find(id);

    public List<Disciplina> ConsultarDisciplinas() => context is null
        ? memoria.ToList() : context.Disciplinas.ToList();

    public List<Disciplina> ConsultarAtivos() => ConsultarDisciplinas().Where(e => !e.Excluido).ToList();

    public void Salvar() => context?.SaveChanges();

    public void Excluir(Disciplina entidade)
    {
        entidade.Excluir();
        Salvar();
    }
}
