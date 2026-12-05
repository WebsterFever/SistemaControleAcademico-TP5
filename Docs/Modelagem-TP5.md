# Modelagem TP5

| Associação | Multiplicidade na primeira entidade | Multiplicidade na segunda entidade |
|---|---|---|
| Turma — Aluno | 0..* | 2..5 |
| Turma — Professor | 0..* | 1 |
| Turma — Disciplina | 0..* | 1 |

Uma turma em preparação pode ter menos de dois alunos e ainda não possuir professor ou disciplina. A abertura exige todas as associações obrigatórias.

A exclusão lógica preserva o registro e seus relacionamentos históricos, marcando Excluido como verdadeiro. Registros excluídos continuam consultáveis, mas não podem participar de novas matrículas ou alocações.

## Diagrama

```mermaid
classDiagram
Turma "0..*" -- "2..5" Aluno
Turma "0..*" -- "1" Professor
Turma "0..*" -- "1" Disciplina
```

## Validação
Execute dotnet run -- --test para verificar as operações pela camada UI compartilhada. Execute também as interfaces com SQL Server para validar a persistência.
