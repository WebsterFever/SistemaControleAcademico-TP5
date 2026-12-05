using SistemaControleAcademico.Repository;
using SistemaControleAcademico.Service;
using SistemaControleAcademico.UI;
namespace SistemaControleAcademico.Tests;
public static class TestesSistema
{
    public static void Executar()
    {
        var ar = new AlunoRepository();
        var pr = new ProfessorRepository();
        var dr = new DisciplinaRepository();
        var tr = new TurmaRepository();
        var ui = new Operacoes(new AlunoService(ar,tr), new ProfessorService(pr,tr),
            new DisciplinaService(dr,tr), new TurmaService(tr,ar,pr,dr));
        string Run(int op,string a="",string b="") => ui.Executar(op,a,b);
        int falhas=0, total=0;
        void Testar(string nome, Action acao)
        {
            total++;
            try { acao(); Console.WriteLine("[OK] "+nome); }
            catch(Exception e) { falhas++; Console.WriteLine("[FALHA] "+nome+": "+e.Message); }
        }
        void Check(bool ok) { if(!ok) throw new Exception("Resultado inesperado."); }
        void Erro<T>(Action acao) where T:Exception
        {
            try { acao(); } catch(T) { return; }
            throw new Exception("Exceção esperada: "+typeof(T).Name);
        }
        Testar("Cadastrar e listar alunos",()=>{Run(1,"Ana");Run(1,"Bruno");Check(Run(2).Contains("Ana"));});
        Testar("Nome inválido",()=>Erro<ArgumentException>(()=>Run(1,"Al")));
        Testar("Cadastrar e listar professor",()=>{Run(5,"Carlos");Check(Run(6).Contains("Carlos"));});
        Testar("Cadastrar e listar disciplina",()=>{Run(9,"Matemática");Check(Run(10).Contains("Matemática"));});
        Testar("Criar e listar turma",()=>{Run(13,"Turma A");Check(Run(14).Contains("Turma A"));});
        Testar("Mínimo de alunos",()=>Erro<InvalidOperationException>(()=>Run(18,"1")));
        Testar("Matrículas e pauta",()=>{Run(15,"1","1");Run(15,"1","2");Check(Run(21,"1").Contains("Bruno"));});
        Testar("Matrícula duplicada",()=>Erro<InvalidOperationException>(()=>Run(15,"1","1")));
        Testar("Professor obrigatório",()=>Erro<InvalidOperationException>(()=>Run(18,"1")));
        Testar("Alocar professor",()=>{Run(16,"1","1");Check(Run(8,"1").Contains("Turma A"));});
        Testar("Disciplina obrigatória",()=>Erro<InvalidOperationException>(()=>Run(18,"1")));
        Testar("Alocar disciplina",()=>{Run(17,"1","1");Check(Run(12,"1").Contains("Turma A"));});
        Testar("Turmas do aluno",()=>Check(Run(4,"1").Contains("Turma A")));
        Testar("Abrir turma",()=>{Run(18,"1");Check(tr.ConsultarTurma(1)!.Aberta);});
        Testar("Não excluir turma aberta",()=>Erro<InvalidOperationException>(()=>Run(20,"1")));
        Testar("Limite de cinco alunos",()=>{for(int i=3;i<=6;i++){Run(1,"Aluno "+i);if(i<=5)Run(15,"1",i.ToString());}Erro<InvalidOperationException>(()=>Run(15,"1","6"));});
        Testar("Exclusão lógica aluno",()=>{Run(3,"6");Check(ar.ConsultarAluno(6)!.Excluido);Run(13,"Turma B");Erro<InvalidOperationException>(()=>Run(15,"2","6"));});
        Testar("Exclusão lógica professor",()=>{Run(7,"1");Check(pr.ConsultarProfessor(1)!.Excluido);Erro<InvalidOperationException>(()=>Run(16,"2","1"));});
        Testar("Exclusão lógica disciplina",()=>{Run(11,"1");Check(dr.ConsultarDisciplina(1)!.Excluido);Erro<InvalidOperationException>(()=>Run(17,"2","1"));});
        Testar("Preservar histórico",()=>Check(Run(8,"1").Contains("Turma A") && Run(12,"1").Contains("Turma A")));
        Testar("Fechar turma",()=>{Run(19,"1");Check(!tr.ConsultarTurma(1)!.Aberta);});
        Testar("Excluir turma fechada",()=>{Run(20,"1");Check(tr.ConsultarTurma(1)==null);});
        Console.WriteLine($"Resultado: {total-falhas}/{total} aprovados.");
        Environment.ExitCode=falhas==0?0:1;
    }
}
