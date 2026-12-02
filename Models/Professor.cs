namespace SistemaControleAcademico.Models;

public class Professor
{
    public int IdProfessor { get; private set; }
    public string Nome { get; private set; }
    public bool Excluido { get; private set; }

    public Professor(int idProfessor, string nome)
    {
        if (idProfessor <= 0) throw new ArgumentException("O ID deve ser maior que zero.");
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length <= 2)
            throw new ArgumentException("O nome deve ter mais de dois caracteres.");
        IdProfessor = idProfessor;
        Nome = nome.Trim();
    }

    public void Excluir()
    {
        if (Excluido) throw new InvalidOperationException("Registro já excluído.");
        Excluido = true;
    }

    public override string ToString() =>
        $"Professor: {IdProfessor} - {Nome} | Excluído: {Excluido}";
}
