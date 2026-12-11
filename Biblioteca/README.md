# 📚 Biblioteca — Trabalho Prático C# / .NET Core

Solução em **.NET 8** com arquitetura em camadas, persistência em **PostgreSQL** via **Entity Framework Core (Code-First)**, interface web em **ASP.NET Core MVC (Razor)** e **API REST**.

---

## 1. Identificação

| Integrante(s) | *Flávio Júnio Dável Vinhal* <br> *João Marcos Oliveira Tiago* |
|---|---|
| **Domínio escolhido** | **Biblioteca** — `Autor` (1) → `Livro` (N) |

### Entidades

| Autor (pai) | Livro (filha) |
|---|---|
| `Id` (int, PK) | `Id` (int, PK) |
| `Nome` (string) | `Titulo` (string) |
| `Nacionalidade` (string) | `Isbn` (string, único) |
| `DataNascimento` (date) | `AnoPublicacao` (int) |
| `Email` (string, opcional) | `QuantidadeEstoque` (int) |
| | `AutorId` (int, **FK** → Autor) |

---

## 2. Comandos de Execução

### Pré-requisitos
- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL rodando em `localhost:5432` com usuário `postgres` / senha `postgres`
  (a string de conexão fica em `src/Biblioteca.Web/appsettings.json`)
- Ferramenta do EF Core (instalar uma única vez):

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

### Passo a passo (a partir da raiz do repositório)

```bash
# 1. Restaurar pacotes e compilar
dotnet restore
dotnet build

# 2. Aplicar as migrations (cria o banco "trabalho_dotnet" e as tabelas)
dotnet ef database update --project src/Biblioteca.Infrastructure --startup-project src/Biblioteca.Web

# 3. Iniciar a aplicação
dotnet run --project src/Biblioteca.Web
```

Depois de iniciar:

| Recurso | URL |
|---|---|
| Interface Web (MVC) | http://localhost:5080 |
| Swagger (API REST) | http://localhost:5080/swagger |

> Para criar uma nova migration (caso altere as entidades):
> `dotnet ef migrations add NomeDaMigration --project src/Biblioteca.Infrastructure --startup-project src/Biblioteca.Web`

---

## 3. Exemplos de Requisição JSON

> ⚠️ Cadastre primeiro um **Autor** (via tela `/Autores` ou `POST /api/autores`), pois todo Livro precisa de um `autorId` válido.
> Também há um arquivo pronto para testes em [`src/Biblioteca.Web/Biblioteca.Web.http`](src/Biblioteca.Web/Biblioteca.Web.http) (VS / VS Code / Rider).

### POST `/api/livros` — cria um livro (retorna **201 Created**)

```json
{
  "titulo": "Dom Casmurro",
  "isbn": "978-85-359-0277-1",
  "anoPublicacao": 1899,
  "quantidadeEstoque": 10,
  "autorId": 1
}
```

### PUT `/api/livros/1` — atualiza o livro de Id 1 (retorna **200 OK**)

```json
{
  "titulo": "Dom Casmurro (Edição Comentada)",
  "isbn": "978-85-359-0277-1",
  "anoPublicacao": 1899,
  "quantidadeEstoque": 25,
  "autorId": 1
}
```

### POST `/api/autores` — cria um autor (retorna **201 Created**)

```json
{
  "nome": "Machado de Assis",
  "nacionalidade": "Brasileira",
  "dataNascimento": "1839-06-21",
  "email": "machado@academia.org.br"
}
```

### PUT `/api/autores/1` — atualiza o autor de Id 1 (retorna **200 OK**)

```json
{
  "nome": "Joaquim Maria Machado de Assis",
  "nacionalidade": "Brasileira",
  "dataNascimento": "1839-06-21",
  "email": "machado@academia.org.br"
}
```

---

## 4. Endpoints da API REST

Rota base: `api/[controller]` (`[ApiController]`)

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| GET | `/api/livros` | Lista todos os livros (com nome do autor) | 200 |
| GET | `/api/livros/{id}` | Busca por Id | 200 / 404 |
| POST | `/api/livros` | Cria um livro | 201 / 400 |
| PUT | `/api/livros/{id}` | Atualiza um livro | 200 / 400 / 404 |
| DELETE | `/api/livros/{id}` | Remove um livro | 204 / 404 |
| GET | `/api/autores` | Lista todos os autores | 200 |
| GET | `/api/autores/{id}` | Busca por Id | 200 / 404 |
| POST | `/api/autores` | Cria um autor | 201 / 400 |
| PUT | `/api/autores/{id}` | Atualiza um autor | 200 / 400 / 404 |
| DELETE | `/api/autores/{id}` | Remove um autor (400 se tiver livros) | 204 / 400 / 404 |

Erros são devolvidos no formato `ProblemDetails`, por exemplo:

```json
{
  "title": "Regra de negócio violada.",
  "status": 400,
  "detail": "A quantidade em estoque não pode ser negativa."
}
```

---

## 5. Regras de Negócio (camada `Application`)

As regras ficam nos serviços (`AutorService` / `LivroService`), **fora dos Controllers**, e lançam `RegraNegocioException` quando violadas. Na API viram **400 Bad Request**; nas telas MVC aparecem como mensagem de erro.

| # | Regra | Onde |
|---|---|---|
| RN01 | Não é permitido **excluir um Autor que possua Livros** vinculados | `AutorService.ExcluirAsync` |
| RN02 | A **data de nascimento** do autor não pode ser futura | `AutorService` |
| RN03 | A **quantidade em estoque** não pode ser negativa | `LivroService` |
| RN04 | O **ano de publicação** deve estar entre 1450 e o ano atual | `LivroService` |
| RN05 | O **autor** informado no livro deve existir | `LivroService` |
| RN06 | Não pode haver dois livros com o mesmo **ISBN** | `LivroService` |

Registros inexistentes lançam `EntidadeNaoEncontradaException` → **404 Not Found**.

---

## 6. Estrutura da Solução

```
Biblioteca.sln
└── src/
    ├── Biblioteca.Domain/            (Class Library — sem dependências)
    │   ├── Entities/                 Autor, Livro
    │   ├── Interfaces/               IRepository<T>, IAutorRepository, ILivroRepository
    │   └── Exceptions/               RegraNegocioException, EntidadeNaoEncontradaException
    │
    ├── Biblioteca.Infrastructure/    (Class Library → Domain)
    │   ├── Data/                     BibliotecaDbContext
    │   ├── Mappings/                 AutorMap, LivroMap (Fluent API, relacionamento 1:N)
    │   ├── Migrations/               Histórico de migrations (PostgreSQL)
    │   ├── Repositories/             Repository<T>, AutorRepository, LivroRepository
    │   └── DependencyInjection.cs    AddInfrastructure()
    │
    ├── Biblioteca.Application/       (Class Library → Domain)
    │   ├── Interfaces/               IAutorService, ILivroService
    │   └── Services/                 AutorService, LivroService (regras de negócio)
    │
    └── Biblioteca.Web/               (ASP.NET Core MVC → Application, Infrastructure)
        ├── Controllers/              HomeController, AutoresController, LivrosController (MVC)
        ├── Controllers/Api/          AutoresController, LivrosController ([ApiController])
        ├── Filters/                  ApiExceptionFilterAttribute (exceção → 400/404)
        ├── Models/ViewModels/        AutorFormViewModel, LivroFormViewModel (com SelectList)
        ├── Models/Dtos/              DTOs de request/response da API
        ├── Views/                    Razor (.cshtml) com Tag Helpers
        └── Biblioteca.Web.http       Requisições de teste
```

### Destaques técnicos
- **Code-First** com migration `CriacaoInicial` versionada em `Infrastructure/Migrations`.
- Relacionamento **1:N** configurado via Fluent API (`HasMany/WithOne/HasForeignKey`) com `DeleteBehavior.Restrict` e índice único no ISBN.
- Listagem de livros usa **`.Include(l => l.Autor)`** para exibir o nome do autor.
- Formulários de livro usam **`<select asp-for="AutorId" asp-items="Model.Autores">`** alimentado por `SelectList`.
- Views usam os Tag Helpers **`asp-for`**, **`asp-action`**, **`asp-controller`**, `asp-route-id`, `asp-validation-for`.
- DTOs na API evitam ciclos de serialização (Autor ↔ Livros) e expõem `autorNome`.
