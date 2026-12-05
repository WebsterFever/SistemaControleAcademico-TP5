using SistemaControleAcademico.Models;
using SistemaControleAcademico.Repository;

namespace SistemaControleAcademico.Service;

public class TurmaService
{
    private readonly TurmaRepository turmaRepository;
    private readonly AlunoRepository alunoRepository;
    private readonly ProfessorRepository professorRepository;
    private readonly DisciplinaRepository disciplinaRepository;

    public TurmaService(TurmaRepository turmas, AlunoRepository alunos)
        : this(turmas, alunos, new ProfessorRepository(), new DisciplinaRepository()) { }

    public TurmaService(TurmaRepository turmas, AlunoRepository alunos,
        ProfessorRepository professores, DisciplinaRepository disciplinas)
    {
        turmaRepository = turmas;
        alunoRepository = alunos;
        professorRepository = professores;
        disciplinaRepository = disciplinas;
    }

    public int Criar(string nome)
    {
        int id = checked(turmaRepository.ConsultarTurmas().Select(t => t.IdTurma).DefaultIfEmpty(0).Max() + 1);
        Criar(id, nome);
        return id;
    }

    public void Criar(int id, string nome)
    {
        var turma = new Turma(id, nome);
        if (turmaRepository.ConsultarTurma(id) is not null)
            throw new InvalidOperationException($"Já existe uma turma com ID {id}.");
        turmaRepository.Criar(turma);
    }

    public Turma ConsultarTurma(int id) =>
        turmaRepository.ConsultarTurma(id) ?? throw new KeyNotFoundException($"Turma {id} não encontrada.");

    public List<Turma> ConsultarTurmas() => turmaRepository.ConsultarTurmas();

    public void Matricular(int idTurma, int idAluno)
    {
        var turma = ConsultarTurma(idTurma);
        var aluno = alunoRepository.ConsultarAluno(idAluno)
            ?? throw new KeyNotFoundException($"Aluno {idAluno} não encontrado.");
        turma.Matricular(aluno);
        turmaRepository.Salvar();
    }

    public void AlocarProfessor(int idTurma, int idProfessor)
    {
        var turma = ConsultarTurma(idTurma);
        var professor = professorRepository.ConsultarProfessor(idProfessor)
            ?? throw new KeyNotFoundException($"Professor {idProfessor} não encontrado.");
        turma.AlocarProfessor(professor);
        turmaRepository.Salvar();
    }

    public void AlocarDisciplina(int idTurma, int idDisciplina)
    {
        var turma = ConsultarTurma(idTurma);
        var disciplina = disciplinaRepository.ConsultarDisciplina(idDisciplina)
            ?? throw new KeyNotFoundException($"Disciplina {idDisciplina} não encontrada.");
        turma.AlocarDisciplina(disciplina);
        turmaRepository.Salvar();
    }

    public void Abrir(int idTurma)
    {
        ConsultarTurma(idTurma).Abrir();
        turmaRepository.Salvar();
    }

    public void Fechar(int idTurma)
    {
        ConsultarTurma(idTurma).Fechar();
        turmaRepository.Salvar();
    }

    public List<Aluno> ConsultarPauta(int idTurma) => ConsultarTurma(idTurma).Alunos.ToList();

    public void Excluir(int idTurma) => turmaRepository.Excluir(ConsultarTurma(idTurma));
}
