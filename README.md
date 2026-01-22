# TodoApp API

RESTful API para gerenciamento de tarefas (Todos) seguindo Clean Architecture com .NET 10 e SQL Server.

## 🚀 Tecnologias

- **.NET 10**
- **Entity Framework Core** com SQL Server
- **Clean Architecture** (Domain, Application, Infrastructure, WebAPI)
- **Swagger/OpenAPI** para documentação
- **SQLite** para storage

## 📋 Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## 🏃 Como Rodar

### 1. Iniciar o SQL Server

```bash
docker-compose up -d
```

Isso iniciará um container SQL Server na porta 1433 com as credenciais:
- **Usuário**: `sa`
- **Senha**: `YourStrong!Passw0rd`

### 2. Executar a Aplicação

```bash
dotnet run --project src/TodoApp.WebAPI
```

> **Nota**: As migrations do banco de dados são aplicadas automaticamente ao iniciar a aplicação.

A API estará disponível em:
- **HTTP**: http://localhost:5218
- **Swagger**: http://localhost:5218/swagger

## 📡 Endpoints da API

### Sincronizar Dados

```bash
POST /api/todos/sync
```
Carrega dados de https://jsonplaceholder.typicode.com/todos

### Listar Tarefas

```bash
GET /api/todos?page=1&pageSize=10&title=expedita&sort=title&order=asc
```

**Query Parameters:**
- `page`: número da página (padrão: 1)
- `pageSize`: itens por página (padrão: 10, máx: 100)
- `title`: filtrar por título (busca parcial)
- `sort`: ordenar por campo (`id`, `userid`, `title`, `completed`)
- `order`: ordem (`asc`, `desc`)

### Buscar por ID

```bash
GET /api/todos/{id}
```

### Atualizar Tarefa

```bash
PUT /api/todos/{id}
Content-Type: application/json

{
  "completed": true
}
```

## 🔒 Regra de Negócio

Cada usuário pode ter **no máximo 5 tarefas incompletas**. Ao tentar marcar uma 6ª tarefa como incompleta, a API retorna HTTP 400 com mensagem explicativa.

## 🧪 Testando a API

```bash
# 1. Sincronizar dados
curl -X POST http://localhost:5218/api/todos/sync

# 2. Listar com paginação
curl "http://localhost:5218/api/todos?page=1&pageSize=5"

# 3. Filtrar por título
curl "http://localhost:5218/api/todos?title=expedita"

# 4. Buscar por ID
curl http://localhost:5218/api/todos/1

# 5. Atualizar tarefa
curl -X PUT http://localhost:5218/api/todos/1 \
  -H "Content-Type: application/json" \
  -d '{"completed": true}'
```

## 📁 Estrutura do Projeto

```
TodoApp/
├── src/
│   ├── TodoApp.Domain/          # Entidades e interfaces
│   ├── TodoApp.Application/     # Lógica de negócio e DTOs
│   ├── TodoApp.Infrastructure/  # EF Core, repositórios
│   └── TodoApp.WebAPI/          # Controllers e configuração
├── docker-compose.yml           # SQL Server container
└── README.md
```

## 🛠️ Desenvolvimento

### Criar Nova Migration

```bash
dotnet ef migrations add NomeDaMigracao --project src/TodoApp.Infrastructure --startup-project src/TodoApp.WebAPI
```

### Reverter Migration

```bash
dotnet ef database update NomeDaMigracaoAnterior --project src/TodoApp.Infrastructure --startup-project src/TodoApp.WebAPI
```

## 📝 Notas

- A string de conexão está em `src/TodoApp.WebAPI/appsettings.Development.json`
- O banco de dados é criado automaticamente na primeira migration
- Os dados sincronizados do JSONPlaceholder substituem os dados existentes
