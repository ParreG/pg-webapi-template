# pg-webapi-template

A personal .NET Web API template I built to stop copy-pasting the same boilerplate every time I start a new project. It follows a four-layer architecture (Controllers, Services, Repositories, Data) and comes with enough already set up so I can focus on actual business logic.

---

## What's included

- **ASP.NET Core 9** Web API
- **Entity Framework Core 9** with SQL Server
- **Scalar** instead of Swagger (dark mode, cus light attracts bugs)
- **Four-layer architecture** – Controllers → Services → Repositories → Data
- **BaseEntity** with `Id`, `CreatedAt`, `UpdatedAt` and soft delete (`DeletedAt`)
- **Generic `IRepository<T>`** with a concrete `Repository<T>` implementation ready to use
- **`BaseEntityConfiguration<T>`** – inherit it in your entity configs to get base mappings for free
- **`ServiceResponse<T>`** record for consistent API responses
- **`Validations.resx`** – all user-facing error messages in one place, with PG-prefixed error codes (`PG400`, `PG404`, etc.)
- **JWT Bearer authentication** configurable via `appsettings` – supports self-issued tokens or Clerk
- **`DependencyInjections`** and **`AuthConfiguration`** extension methods to keep `Program.cs` clean
- **`ValidationController`** – returns all validation messages as JSON, useful for frontend consumers
- **xUnit** test project with a sample test
- **GitHub Actions** CI pipeline that builds and runs tests on every push
- **Docker Compose** for running SQL Server locally without LocalDB
- **`init.ps1`** script for quick project initialization

---

## Project structure

```
pg-webapi-template/
├── .github/
│   └── workflows/
│       └── ci.yml
├── .template.config/
│   └── template.json
├── src/
│   └── PG.ProjectName/
│       ├── Common/
│       │   └── ServiceResponse.cs
│       ├── Configurations/
│       │   ├── AuthConfiguration.cs
│       │   ├── BaseEntityConfiguration.cs
│       │   └── DependencyInjections.cs
│       ├── Controllers/
│       │   └── ValidationController.cs
│       ├── Data/
│       │   └── AppDbContext.cs
│       ├── DTOs/
│       ├── Models/
│       │   └── BaseEntity.cs
│       ├── Repositories/
│       │   ├── Interfaces/
│       │   │   └── IRepository.cs
│       │   └── Repository.cs
│       ├── Resources/
│       │   └── Validations.resx
│       ├── Services/
│       │   ├── Interfaces/
│       │   │   └── IValidationService.cs
│       │   └── ValidationService.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── Program.cs
├── tests/
│   └── PG.ProjectName.Tests/
│       └── ValidationServiceTests.cs
├── docker-compose.yml
├── init.ps1
└── README.md
```

---

## How to use it

There are three ways to use this template depending on what you prefer.

---

### Option 1 – dotnet new (recommended)

You don't need to clone this repo. All you need is .NET installed on your machine.

Install the template directly from GitHub — this only needs to be done once:

```bash
git clone https://github.com/ParreG/pg-webapi-template.git
dotnet new install ./pg-webapi-template
```

Then navigate to the folder where you want to create your project and run:

```bash
dotnet new pg-webapi -n "Your.ProjectName"
```

A folder called `Your.ProjectName` is created with all files already set up. Every occurrence of `PG.ProjectName` is replaced with your project name — in file names, folder names and inside the code.

To uninstall the template:

```bash
dotnet new uninstall ./pg-webapi-template
```

---

### Option 2 – GitHub Template Repository

Click the **"Use this template"** button on GitHub to create a new repo based on this one. `PG.ProjectName` won't be renamed automatically, so run the `init.ps1` script afterwards (see Option 3).

---

### Option 3 – init.ps1 script

If you created a repo from the GitHub template, clone it and run the script from the root:

```bash
git clone https://github.com/your-username/your-new-repo.git
cd your-new-repo
.\init.ps1
```

The script asks for a project name. **Use the same name as your GitHub repo** (e.g. `Restaurant.API`) so that namespaces, file names and the solution file all match. It then replaces every occurrence of `PG.ProjectName` throughout the codebase, renames files and folders, writes a new minimal README, commits and pushes to your remote, then deletes itself.

> **Note:** The repo needs a remote set up for the automatic push to work, which it already has if you used GitHub's "Use this template" button. If the push fails, you can commit and push manually.

---

## Database setup

> **Prerequisite:** The EF Core CLI tools must be installed. Run once:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### Option A – LocalDB (Windows default)

No setup required. The connection string in `appsettings.Development.json` uses LocalDB with your project name as the database name.

Once you have added your first entity and created a migration, apply it:

```bash
cd src/PG.ProjectName
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Option B – Docker (cross-platform)

Start SQL Server in a container:

```bash
docker compose up -d
```

Then override the connection string via User Secrets so LocalDB is not used (run from the project folder):

```bash
cd src/PG.ProjectName
dotnet user-secrets set "ConnectionStrings:sqlDatabase" "Server=localhost,1433;Database=PG.ProjectName;User Id=sa;Password=Dev@Passw0rd!;TrustServerCertificate=True;"
```

Then create and apply migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Authentication setup

Authentication is configured via `appsettings`. Set `Auth:Provider` to either `"Local"` or `"Clerk"`.

### Local JWT tokens

Set the following values — use **User Secrets** for `SecretKey` in development (run from the project folder):

```bash
cd src/PG.ProjectName
dotnet user-secrets set "Auth:Local:SecretKey" "your-secret-key-here"
```

```json
"Auth": {
  "Provider": "Local",
  "Local": {
    "Issuer": "https://your-issuer",
    "Audience": "api",
    "SecretKey": ""
  }
}
```

### Clerk

Set `Auth:Provider` to `"Clerk"` and fill in your Clerk frontend API URL:

```json
"Auth": {
  "Provider": "Clerk",
  "Clerk": {
    "Authority": "https://your-instance.clerk.accounts.dev"
  }
}
```

No code changes needed — just configuration.

---

## Running the project

```bash
cd src/PG.ProjectName
dotnet run
```

Then open the Scalar API docs in your browser:

```
https://localhost:{port}/scalar/v1
```

The port is printed in the terminal when the app starts.

---

## Running tests

Run from the solution root:

```bash
dotnet test
```

---

## Adding a new entity

1. Create `Models/YourEntity.cs` inheriting from `BaseEntity`
2. Add `DbSet<YourEntity>` to `AppDbContext`
3. Create `Configurations/YourEntityConfiguration.cs` inheriting from `BaseEntityConfiguration<YourEntity>`
4. Create `Repositories/Interfaces/IYourEntityRepository.cs` inheriting from `IRepository<YourEntity>`
5. Create `Repositories/YourEntityRepository.cs` inheriting from `Repository<YourEntity>`
6. Register it in `DependencyInjections.cs`
7. Run from `src/YourProjectName`:
   ```bash
   dotnet ef migrations add YourMigrationName
   dotnet ef database update
   ```

---

## Tech stack

| Technology | Version |
|---|---|
| .NET | 9.0 |
| ASP.NET Core | 9.0 |
| Entity Framework Core | 9.x |
| xUnit | 2.9.x |
| Scalar | Latest |
| SQL Server | 2022 (Docker) |

---

Built by [Parman Gitijah](https://github.com/ParreG)
