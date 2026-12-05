using SistemaControleAcademico.Models;
using SistemaControleAcademico.Repository;

namespace SistemaControleAcademico.Service;

public class DisciplinaService(DisciplinaRepository disciplinaRepository, TurmaRepository turmaRepository)
{
    public int Criar(string nome)
    {
        int id = checked(disciplinaRepository.ConsultarDisciplinas().Select(e => e.IdDisciplina).DefaultIfEmpty(0).Max() + 1);
        Criar(id, nome);
        return id;
    }

    public void Criar(int id, string nome)
    {
        var entidade = new Disciplina(id, nome);
        if (disciplinaRepository.ConsultarDisciplina(id) is not null)
            throw new InvalidOperationException($"Já existe um registro com ID {id}.");
        disciplinaRepository.Criar(entidade);
    }

    public Disciplina ConsultarDisciplina(int id) =>
        disciplinaRepository.ConsultarDisciplina(id) ?? throw new KeyNotFoundException($"Disciplina {id} não encontrado.");

    public List<Disciplina> ConsultarDisciplinas() => disciplinaRepository.ConsultarDisciplinas();
    public List<Disciplina> ConsultarAtivos() => disciplinaRepository.ConsultarAtivos();

    public void Excluir(int id) => disciplinaRepository.Excluir(ConsultarDisciplina(id));

    public List<Turma> ConsultarTurmasDaDisciplina(int id)
    {
        ConsultarDisciplina(id);
        return turmaRepository.ConsultarTurmasDaDisciplina(id);
    }
}
