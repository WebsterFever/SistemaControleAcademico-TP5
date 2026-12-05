using SistemaControleAcademico.Context;
using SistemaControleAcademico.Repository;
using SistemaControleAcademico.Service;
using SistemaControleAcademico.UI;
using SistemaControleAcademico.Tests;
if (args.Contains("--test")) { TestesSistema.Executar(); return; }
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--web").ToArray());
builder.Services.AddRazorPages();
builder.Services.AddScoped<DatabaseContext>(_ => new DatabaseContextFactory().CreateDbContext([]));
builder.Services.AddScoped<AlunoRepository>();
builder.Services.AddScoped<ProfessorRepository>();
builder.Services.AddScoped<DisciplinaRepository>();
builder.Services.AddScoped<TurmaRepository>();
builder.Services.AddScoped<AlunoService>();
builder.Services.AddScoped<ProfessorService>();
builder.Services.AddScoped<DisciplinaService>();
builder.Services.AddScoped<TurmaService>();
builder.Services.AddScoped<Operacoes>();
var app = builder.Build();
if (args.Contains("--web")) { app.UseStaticFiles(); app.UseRouting(); app.MapRazorPages(); app.Run(); }
else while(true)
{
    for(int i=0;i<Operacoes.Menu.Length;i++) Console.WriteLine($"{i+1} - {Operacoes.Menu[i]}");
    Console.WriteLine("0 - Sair");
    var entrada=Console.ReadLine();
    if(entrada is null or "0") break;
    try {
        int op=int.Parse(entrada);
        if(op<1 || op>Operacoes.Menu.Length) throw new ArgumentException("Opção inválida.");
        var valores=new List<string>();
        foreach(var campo in Operacoes.Campos[op-1]) { Console.Write(campo+": "); valores.Add(Console.ReadLine() ?? ""); }
        using var scope=app.Services.CreateScope();
        Console.WriteLine(scope.ServiceProvider.GetRequiredService<Operacoes>().Executar(op,valores.ElementAtOrDefault(0) ?? "",valores.ElementAtOrDefault(1) ?? ""));
    } catch(Exception ex) { Console.WriteLine("Erro: "+ex.Message); }
}