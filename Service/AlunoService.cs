using SistemaControleAcademico.Models;
using SistemaControleAcademico.Repository;

namespace SistemaControleAcademico.Service;

public class AlunoService(AlunoRepository alunoRepository, TurmaRepository turmaRepository)
{
    public int Criar(string nome)
    {
        int id = checked(alunoRepository.ConsultarAlunos().Select(e => e.IdAluno).DefaultIfEmpty(0).Max() + 1);
        Criar(id, nome);
        return id;
    }

    public void Criar(int id, string nome)
    {
        var entidade = new Aluno(id, nome);
        if (alunoRepository.ConsultarAluno(id) is not null)
            throw new InvalidOperationException($"Já existe um registro com ID {id}.");
        alunoRepository.Criar(entidade);
    }

    public Aluno ConsultarAluno(int id) =>
        alunoRepository.ConsultarAluno(id) ?? throw new KeyNotFoundException($"Aluno {id} não encontrado.");

    public List<Aluno> ConsultarAlunos() => alunoRepository.ConsultarAlunos();
    public List<Aluno> ConsultarAtivos() => alunoRepository.ConsultarAtivos();

    public void Excluir(int id) => alunoRepository.Excluir(ConsultarAluno(id));

    public List<Turma> ConsultarTurmasDoAluno(int id)
    {
        ConsultarAluno(id);
        return turmaRepository.ConsultarTurmasDoAluno(id);
    }
}
