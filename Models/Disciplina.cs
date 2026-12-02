namespace SistemaControleAcademico.Models;

public class Disciplina
{
    public int IdDisciplina { get; private set; }
    public string Nome { get; private set; }
    public bool Excluido { get; private set; }

    public Disciplina(int idDisciplina, string nome)
    {
        if (idDisciplina <= 0) throw new ArgumentException("O ID deve ser maior que zero.");
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length <= 2)
            throw new ArgumentException("O nome deve ter mais de dois caracteres.");
        IdDisciplina = idDisciplina;
        Nome = nome.Trim();
    }

    public void Excluir()
    {
        if (Excluido) throw new InvalidOperationException("Registro já excluído.");
        Excluido = true;
    }

    public override string ToString() =>
        $"Disciplina: {IdDisciplina} - {Nome} | Excluído: {Excluido}";
}
