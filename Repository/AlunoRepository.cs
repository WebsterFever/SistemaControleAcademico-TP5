using SistemaControleAcademico.Context;
using SistemaControleAcademico.Models;

namespace SistemaControleAcademico.Repository;

public class AlunoRepository
{
    private readonly DatabaseContext? context;
    private readonly List<Aluno> memoria = new();

    public AlunoRepository() { }
    public AlunoRepository(DatabaseContext context) => this.context = context;

    public void Criar(Aluno entidade)
    {
        if (context is null) memoria.Add(entidade);
        else { context.Alunos.Add(entidade); context.SaveChanges(); }
    }

    public Aluno? ConsultarAluno(int id) => context is null
        ? memoria.FirstOrDefault(e => e.IdAluno == id)
        : context.Alunos.Find(id);

    public List<Aluno> ConsultarAlunos() => context is null
        ? memoria.ToList() : context.Alunos.ToList();

    public List<Aluno> ConsultarAtivos() => ConsultarAlunos().Where(e => !e.Excluido).ToList();

    public void Salvar() => context?.SaveChanges();

    public void Excluir(Aluno entidade)
    {
        entidade.Excluir();
        Salvar();
    }
}
