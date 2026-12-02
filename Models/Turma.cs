namespace SistemaControleAcademico.Models;

public class Turma
{
    private readonly List<Aluno> alunos = new();
    public int IdTurma { get; private set; }
    public string Nome { get; private set; }
    public IReadOnlyList<Aluno> Alunos => alunos.AsReadOnly();
    public bool Aberta { get; private set; }
    public int? IdProfessor { get; private set; }
    public int? IdDisciplina { get; private set; }
    public Professor? Professor { get; private set; }
    public Disciplina? Disciplina { get; private set; }

    public Turma(int idTurma, string nome)
    {
        if (idTurma <= 0) throw new ArgumentException("O ID da turma deve ser maior que zero.");
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length <= 2)
            throw new ArgumentException("O nome da turma deve ter mais de dois caracteres.");
        IdTurma = idTurma;
        Nome = nome.Trim();
    }

    public void Matricular(Aluno aluno)
    {
        if (aluno.Excluido) throw new InvalidOperationException("Aluno excluído não pode ser matriculado.");
        if (alunos.Any(a => a.IdAluno == aluno.IdAluno))
            throw new InvalidOperationException("Aluno já matriculado nesta turma.");
        if (alunos.Count >= 5)
            throw new InvalidOperationException("Uma turma pode ter no máximo cinco alunos.");
        alunos.Add(aluno);
    }

    public void AlocarProfessor(Professor professor)
    {
        if (professor.Excluido) throw new InvalidOperationException("Professor excluído não pode ser alocado.");
        Professor = professor;
        IdProfessor = professor.IdProfessor;
    }

    public void AlocarDisciplina(Disciplina disciplina)
    {
        if (disciplina.Excluido) throw new InvalidOperationException("Disciplina excluída não pode ser alocada.");
        Disciplina = disciplina;
        IdDisciplina = disciplina.IdDisciplina;
    }

    public void Abrir()
    {
        if (Aberta) throw new InvalidOperationException("A turma já está aberta.");
        if (alunos.Count < 2) throw new InvalidOperationException("A turma precisa de pelo menos dois alunos.");
        if (alunos.Any(a => a.Excluido)) throw new InvalidOperationException("A turma contém aluno excluído.");
        if (Professor is null) throw new InvalidOperationException("A turma precisa de um professor alocado.");
        if (Professor.Excluido) throw new InvalidOperationException("O professor alocado está excluído.");
        if (Disciplina is null) throw new InvalidOperationException("A turma precisa de uma disciplina alocada.");
        if (Disciplina.Excluido) throw new InvalidOperationException("A disciplina alocada está excluída.");
        Aberta = true;
    }

    public void Fechar()
    {
        if (!Aberta) throw new InvalidOperationException("A turma já está fechada.");
        Aberta = false;
    }

    public override string ToString() =>
        $"Turma: {IdTurma} - {Nome} | Aberta: {Aberta} | Alunos: {alunos.Count} | Professor: {Professor?.ToString() ?? "Não alocado"} | Disciplina: {Disciplina?.ToString() ?? "Não alocada"}";
}
