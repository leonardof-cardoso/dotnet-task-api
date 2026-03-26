# TaskManagerAPI

Uma API simples de gestao de tarefas feita com ASP.NET Core, Entity Framework Core e SQLite.

A ideia deste projeto foi montar uma base enxuta, organizada e facil de entender. Em vez de concentrar tudo no controller, a aplicacao foi separada em camadas para deixar a manutencao mais tranquila e o codigo mais legivel.

## O que a API faz

- cadastra tarefas
- lista todas as tarefas
- busca uma tarefa por id
- atualiza uma tarefa existente
- remove uma tarefa
- marca uma tarefa como concluida

## Tecnologias usadas

- .NET 7
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger

## Estrutura do projeto

```text
TaskManagerAPI
|-- Controllers
|-- Data
|-- DTOs
|-- Models
|-- Repositories
|-- Services
|-- Properties
|-- Program.cs
|-- appsettings.json
```

## Como rodar o projeto

Na raiz da pasta `TaskManagerAPI`, execute:

```bash
dotnet restore
dotnet run
```

Quando a aplicacao iniciar, o Swagger fica disponivel em um destes enderecos:

- `https://localhost:7138/swagger`
- `http://localhost:5138/swagger`

O banco `tasks.db` e criado automaticamente na primeira execucao.

## Endpoints

| Metodo | Rota | Funcao |
|---|---|---|
| GET | `/tasks` | Retorna todas as tarefas |
| GET | `/tasks/{id}` | Retorna uma tarefa especifica |
| POST | `/tasks` | Cria uma nova tarefa |
| PUT | `/tasks/{id}` | Atualiza os dados de uma tarefa |
| DELETE | `/tasks/{id}` | Remove uma tarefa |
| PATCH | `/tasks/{id}/complete` | Marca a tarefa como concluida |

## Exemplos de uso

### Criando uma tarefa

```http
POST /tasks
Content-Type: application/json

{
  "title": "Estudar ASP.NET Core",
  "description": "Montar uma API de tarefas para portfolio"
}
```

### Atualizando uma tarefa

```http
PUT /tasks/1
Content-Type: application/json

{
  "title": "Estudar ASP.NET Core e EF Core",
  "description": "Adicionar persistencia com SQLite",
  "isCompleted": false
}
```

### Marcando como concluida

```http
PATCH /tasks/1/complete
```

### Exemplo de resposta

```json
{
  "id": 1,
  "title": "Estudar ASP.NET Core",
  "description": "Montar uma API de tarefas para portfolio",
  "isCompleted": false,
  "createdAt": "2026-03-25T12:00:00Z"
}
```

## Decisoes de implementacao

Alguns pontos que eu procurei manter durante o desenvolvimento:

- separacao entre controller, service e repository
- operacoes assincronas com `async/await`
- uso de DTOs para entrada e saida
- codigos HTTP coerentes com cada operacao
- persistencia local com SQLite para facilitar testes

## Proximos passos

Se eu fosse continuar esse projeto, os proximos pontos seriam:

- adicionar testes automatizados
- incluir validacoes mais detalhadas
- versionar a API
- adicionar autenticacao
