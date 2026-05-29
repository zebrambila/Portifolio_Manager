# Guia de Setup da Base de Dados

Este documento fornece instruções passo a passo para configurar a base de dados PostgreSQL e aplicar as migrações do Entity Framework Core.

## 📋 Pré-requisitos

- PostgreSQL 12+ instalado e rodando
- .NET 8 SDK
- Entity Framework Core CLI (instalação global)

## 🚀 Passo 1: Preparar a Base de Dados PostgreSQL

### Opção A: Using PostgreSQL CLI (Linux/Mac/Windows)

```bash
# Conectar ao PostgreSQL (será solicitada a senha)
psql -U postgres

# Criar a base de dados
CREATE DATABASE portfolio_manager;

# Sair
\q
```

### Opção B: Using pgAdmin (Interface gráfica)

1. Abra pgAdmin
2. Clique direito em "Databases"
3. Crie uma nova database: `portfolio_manager`

### Opção C: Using Docker

```bash
# Criar container PostgreSQL
docker run --name postgres_portfolio \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_DB=portfolio_manager \
  -p 5432:5432 \
  -d postgres:latest

# Verificar se está rodando
docker ps
```

## 🔧 Passo 2: Verificar Configuração de Conexão

Abra o arquivo `src/PortfolioManager.Api/appsettings.json` e verifique:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=5432;Database=portfolio_manager;User Id=postgres;Password=postgres;"
  }
}
```

**Altere se necessário** conforme suas credenciais PostgreSQL.

## 📦 Passo 3: Gerar e Aplicar Migrações

### 3.1 Instalar EF Core CLI (primeira vez)

```bash
# Instalar globalmente
dotnet tool install --global dotnet-ef
```

### 3.2 Criar Migração Inicial

```bash
cd C:\Repos\InvestimentPortifolio

# Gerar migração inicial
dotnet ef migrations add InitialCreate --project src/PortfolioManager.Infra --startup-project src/PortfolioManager.Api
```

**O que isso faz:**
- Cria pasta `Migrations` em `src/PortfolioManager.Infra`
- Gera arquivo `{timestamp}_InitialCreate.cs` com SQL para criar tabelas

### 3.3 Aplicar Migração ao Banco

```bash
# Aplicar migrações
dotnet ef database update --project src/PortfolioManager.Infra --startup-project src/PortfolioManager.Api
```

**O que isso faz:**
- Conecta ao PostgreSQL usando connection string
- Cria tabelas: `asset_transactions`, `dividends`, `daily_prices`
- Cria índices e constraints
- Cria tabela `__EFMigrationsHistory` (rastreamento de migrações)

## ✅ Passo 4: Verificar Criação de Tabelas

### Via PostgreSQL CLI

```bash
psql -U postgres -d portfolio_manager

# Listar tabelas
\dt

# Ver estrutura de uma tabela
\d asset_transactions

# Sair
\q
```

### Via pgAdmin

1. Abra pgAdmin
2. Navegue para: Databases > portfolio_manager > Schemas > public > Tables
3. Você deve ver 3 tabelas:
   - `asset_transactions`
   - `daily_prices`
   - `dividends`

### Via DBeaver (Recomendado)

1. Crie nova conexão PostgreSQL
2. Host: localhost, Port: 5432
3. Database: portfolio_manager
4. Username: postgres, Password: postgres
5. Verifique as tabelas no navegador

## 🧪 Passo 5: Rodar a API Localmente

```bash
cd C:\Repos\InvestimentPortifolio\src\PortfolioManager.Api

# Executar API
dotnet run
```

**Saída esperada:**
```
Building...
Built successfully in 2.5s

info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to stop.
```

## 📡 Passo 6: Testar Endpoints (Swagger)

1. Abra navegador: http://localhost:5000/swagger
2. Ou HTTPS: https://localhost:7000/swagger

Você deve ver:
- Asset Transactions (POST, GET)
- Dividends (POST, GET)
- Daily Prices (POST, GET)

## 💾 Seed Data (Opcional)

Para adicionar dados iniciais, crie um arquivo com transações de teste:

```bash
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 0,
    "quantity": 100,
    "price": 150.50,
    "custody": "Broker XYZ"
  }'
```

## 🔄 Gerenciar Migrações

### Ver histórico de migrações

```bash
cd C:\Repos\InvestimentPortifolio

dotnet ef migrations list --project src/PortfolioManager.Infra --startup-project src/PortfolioManager.Api
```

### Desfazer última migração (removê-la do BD)

```bash
dotnet ef database update {MigrationName} --project src/PortfolioManager.Infra --startup-project src/PortfolioManager.Api
```

### Remover migração (ainda não aplicada)

```bash
dotnet ef migrations remove --project src/PortfolioManager.Infra --startup-project src/PortfolioManager.Api
```

## 🆘 Solução de Problemas

### Erro: "Connection refused" ao conectar PostgreSQL

**Solução:**
- Verificar se PostgreSQL está rodando: `pg_isready -h localhost -p 5432`
- Verificar porta: `netstat -an | grep 5432`
- Docker: `docker logs postgres_portfolio`

### Erro: "Database 'portfolio_manager' does not exist"

**Solução:**
- Criar database manualmente (veja Passo 1)
- Ou deixar EF Core criar: `dotnet ef database update --connection "Server=localhost;Port=5432;User Id=postgres;Password=postgres;" ...`

### Erro: "Could not find .csproj file"

**Solução:**
```bash
cd C:\Repos\InvestimentPortifolio
# Depois rode os comandos EF Core
```

### Erro: "EF Core Tools not installed"

**Solução:**
```bash
dotnet tool install --global dotnet-ef --version 8.0
```

### Erro: "Validation failed for one or more entities"

**Solução:**
- Validar JSON do endpoint
- Verificar constraints no banco (unique, not null)

## 📚 Referências

- [EF Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Entity Framework Core + PostgreSQL](https://www.npgsql.org/efcore/)

---

**Última atualização**: Mai 2026  
**Versão EF Core**: 8.0.11  
**Versão PostgreSQL**: 12+
