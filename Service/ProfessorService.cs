using SistemaControleAcademico.Models;
using SistemaControleAcademico.Repository;

namespace SistemaControleAcademico.Service;

public class ProfessorService(ProfessorRepository professorRepository, TurmaRepository turmaRepository)
{
    public int Criar(string nome)
    {
        int id = checked(professorRepository.ConsultarProfessores().Select(e => e.IdProfessor).DefaultIfEmpty(0).Max() + 1);
        Criar(id, nome);
        return id;
    }

    public void Criar(int id, string nome)
    {
        var entidade = new Professor(id, nome);
        if (professorRepository.ConsultarProfessor(id) is not null)
            throw new InvalidOperationException($"Já existe um registro com ID {id}.");
        professorRepository.Criar(entidade);
    }

    public Professor ConsultarProfessor(int id) =>
        professorRepository.ConsultarProfessor(id) ?? throw new KeyNotFoundException($"Professor {id} não encontrado.");

    public List<Professor> ConsultarProfessores() => professorRepository.ConsultarProfessores();
    public List<Professor> ConsultarAtivos() => professorRepository.ConsultarAtivos();

    public void Excluir(int id) => professorRepository.Excluir(ConsultarProfessor(id));

    public List<Turma> ConsultarTurmasDoProfessor(int id)
    {
        ConsultarProfessor(id);
        return turmaRepository.ConsultarTurmasDoProfessor(id);
    }
}
