using SistemaControleAcademico.Service;
namespace SistemaControleAcademico.UI;
public class Operacoes(AlunoService alunos, ProfessorService professores, DisciplinaService disciplinas, TurmaService turmas)
{
    public static string[] Menu = ["Cadastrar aluno","Listar alunos","Excluir aluno","Turmas do aluno","Cadastrar professor","Listar professores","Excluir professor","Turmas do professor","Cadastrar disciplina","Listar disciplinas","Excluir disciplina","Turmas da disciplina","Criar turma","Listar turmas","Matricular aluno","Alocar professor","Alocar disciplina","Abrir turma","Fechar turma","Excluir turma","Pauta da turma"];
    public static string[][] Campos = [["Nome"],[],["ID do registro"],["ID do registro"],["Nome"],[],["ID do registro"],["ID do registro"],["Nome"],[],["ID do registro"],["ID do registro"],["Nome"],[],["ID da turma","ID do registro"],["ID da turma","ID do registro"],["ID da turma","ID do registro"],["ID do registro"],["ID do registro"],["ID do registro"],["ID do registro"]];
    public string Executar(int opcao, string primeiro, string segundo)
    {
        string N() => primeiro;
        int A() => int.Parse(primeiro);
        int B() => int.Parse(segundo);
        static string L<T>(IEnumerable<T> itens) => string.Join(Environment.NewLine, itens);
        switch(opcao)
        {
            case 1: return "ID: " + alunos.Criar(N());
            case 2: return L(alunos.ConsultarAlunos());
            case 3: alunos.Excluir(A()); return "Operação realizada.";
            case 4: return L(alunos.ConsultarTurmasDoAluno(A()));
            case 5: return "ID: " + professores.Criar(N());
            case 6: return L(professores.ConsultarProfessores());
            case 7: professores.Excluir(A()); return "Operação realizada.";
            case 8: return L(professores.ConsultarTurmasDoProfessor(A()));
            case 9: return "ID: " + disciplinas.Criar(N());
            case 10: return L(disciplinas.ConsultarDisciplinas());
            case 11: disciplinas.Excluir(A()); return "Operação realizada.";
            case 12: return L(disciplinas.ConsultarTurmasDaDisciplina(A()));
            case 13: return "ID: " + turmas.Criar(N());
            case 14: return L(turmas.ConsultarTurmas());
            case 15: turmas.Matricular(A(), B()); return "Operação realizada.";
            case 16: turmas.AlocarProfessor(A(), B()); return "Operação realizada.";
            case 17: turmas.AlocarDisciplina(A(), B()); return "Operação realizada.";
            case 18: turmas.Abrir(A()); return "Operação realizada.";
            case 19: turmas.Fechar(A()); return "Operação realizada.";
            case 20: turmas.Excluir(A()); return "Operação realizada.";
            case 21: return L(turmas.ConsultarPauta(A()));
            default: throw new ArgumentException("Opção inválida.");
        }
    }
}