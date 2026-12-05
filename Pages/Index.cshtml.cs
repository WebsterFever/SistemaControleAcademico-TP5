using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaControleAcademico.UI;
namespace SistemaControleAcademico.Pages;
public class IndexModel(Operacoes operacoes) : PageModel
{
    public string Resultado { get; private set; } = "";
    public void OnPost(int opcao, string? primeiro, string? segundo)
    {
        try { Resultado = operacoes.Executar(opcao, primeiro ?? "", segundo ?? ""); }
        catch(Exception ex) { Resultado = "Erro: " + ex.Message; }
    }
}