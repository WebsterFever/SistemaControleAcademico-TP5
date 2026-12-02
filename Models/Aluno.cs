namespace SistemaControleAcademico.Models;

public class Aluno
{
    public int IdAluno { get; private set; }
    public string Nome { get; private set; }
    public bool Excluido { get; private set; }

    public Aluno(int idAluno, string nome)
    {
        if (idAluno <= 0) throw new ArgumentException("O ID deve ser maior que zero.");
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length <= 2)
            throw new ArgumentException("O nome deve ter mais de dois caracteres.");
        IdAluno = idAluno;
        Nome = nome.Trim();
    }

    public void Excluir()
    {
        if (Excluido) throw new InvalidOperationException("Registro já excluído.");
        Excluido = true;
    }

    public override string ToString() =>
        $"Aluno: {IdAluno} - {Nome} | Excluído: {Excluido}";
}
