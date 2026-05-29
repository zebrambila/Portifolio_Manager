# Portfolio Manager Backend - .NET 8 DDD Architecture

Sistema de gerenciamento de carteira de investimentos em ações com arquitetura em camadas baseada em Domain-Driven Design (DDD).

## 🏗️ Arquitetura

O projeto segue uma arquitetura rigorosa em 4 camadas:

### 1. **Domain Layer** (`PortfolioManager.Domain`)
Núcleo de negócio sem dependências externas:
- **Entities**: `AssetTransaction`, `Dividend`, `DailyPrice` (agregados raiz imutáveis)
- **Commands**: `CreateAssetTransactionCommand`, `CreateDividendCommand`, `CreateDailyPriceCommand`
- **Handlers**: `CreateAssetTransactionHandler`, `CreateDividendHandler`, `CreateDailyPriceHandler` (padrão Command + Fail Fast)
- **Repositories**: Interfaces `IAssetTransactionRepository`, `IDividendRepository`, `IDailyPriceRepository`, `IUnitOfWork`
- **Enums**: `OperationSide` (Buy/Sell)
- **Results**: `GenericCommandResult<T>` (padrão de resposta padronizada)

**Validações**: Utilizadas **exclusivamente** Data Annotations (.NET) - ZERO Flunt!

### 2. **Infrastructure Layer** (`PortfolioManager.Infra`)
Implementação de dados e serviços externos:
- **DbContext**: `PortfolioManagerDbContext` (Entity Framework Core 8 + PostgreSQL)
- **Repositories**: `AssetTransactionRepository`, `DividendRepository`, `DailyPriceRepository` (EF Core)
- **UnitOfWork**: Implementação com suporte a transações
- **Mapeos EF Core**: Configuração fluent de entidades com índices e constraints

### 3. **API Layer** (`PortfolioManager.Api`)
Camada de apresentação ASP.NET Core:
- **Controllers**: 
  - `AssetTransactionsController` (POST, GET, GET by ticker)
  - `DividendsController` (POST, GET, GET by ticker, GET total)
  - `DailyPricesController` (POST, GET, GET by ticker, GET by date range)
- **Program.cs**: Configuração de DI, DbContext, Handlers
- **appsettings.json**: Configuração do banco de dados PostgreSQL

### 4. **Tests Layer** (`PortfolioManager.Tests`)
Testes unitários com padrão AAA (Arrange, Act, Assert):
- **Fakes**: `FakeAssetTransactionRepository`, `FakeDividendRepository`, `FakeDailyPriceRepository`, `FakeUnitOfWork` (in-memory)
- **Domain Tests**: `AssetTransactionTests`, `DividendTests`, `DailyPriceTests`
- **Handler Tests**: `CreateAssetTransactionHandlerTests`, `CreateDividendHandlerTests`, `CreateDailyPriceHandlerTests`

**Status**: ✅ 47 testes passando

## 📋 Requisitos de Negócio Implementados

### 1. Gestão de Ativos (Asset Transactions)
- ✅ Inserção de transações com: Ticker, Preço, Lado (Buy/Sell), Quantidade, Corretora, Valor Financeiro
- ✅ Validações rigorosas (Required, Range, MaxLength)
- ✅ Soft delete com auditoria (CreatedAt, UpdatedAt, CreatedBy)

### 2. Gestão de Dividendos (Dividends)
- ✅ Registro de dividendos recebidos
- ✅ Data de pagamento (≤ hoje)
- ✅ Validação: Ticker deve ter pelo menos 1 transação de COMPRA
- ✅ Cálculo total de dividendos por ticker

### 3. Histórico de Preços (Daily Prices)
- ✅ Preços de fechamento diários por ativo
- ✅ Restrição: Um preço por ticker/data (unique constraint)
- ✅ Período de datas: Apenas datas passadas (≤ hoje)
- ✅ Consultas por range de datas para gráficos

## 🔍 Padrões de Projeto Aplicados

### ✅ Command Pattern
Toda ação de escrita passa por um Command:
```csharp
var command = new CreateAssetTransactionCommand { ... };
var result = await handler.HandleAsync(command);
```

### ✅ Handler Pattern
Commands processados por Handlers isolados com lógica centralizada:
```csharp
public class CreateAssetTransactionHandler : ICommandHandler<CreateAssetTransactionCommand, GenericCommandResult<AssetTransaction>>
```

### ✅ Repository Pattern
Abstração completa de dados via interfaces:
```csharp
await _unitOfWork.AssetTransactions.CreateAsync(transaction);
```

### ✅ Unit of Work Pattern
Coordenação de múltiplas operações e transações:
```csharp
public interface IUnitOfWork
{
    IAssetTransactionRepository AssetTransactions { get; }
    IDividendRepository Dividends { get; }
    IDailyPriceRepository DailyPrices { get; }
    Task<int> SaveChangesAsync();
    ...
}
```

### ✅ Fail Fast Validation
Validações em dois níveis:
1. **Data Annotations**: Validação automática pelo framework (ASP.NET Core)
2. **Handler Business Logic**: Validações de regras de negócio antes de persistir

### ✅ Entidades Imutáveis
- Construtores privados
- Factory methods (`.Create()`)
- Propriedades com `private set`
- Métodos explícitos para alteração (`.Update()`, `.Delete()`, `.Restore()`)

## 🗄️ Banco de Dados (PostgreSQL)

### Tabelas
- `asset_transactions`: Transações de ativos
- `dividends`: Registros de dividendos
- `daily_prices`: Preços de fechamento diários

### Índices
- Busca por ticker (melhor performance)
- Busca por soft delete
- Unique constraint: (ticker, closing_date) em daily_prices

## 🧪 Execução de Testes

```bash
# Compilar projeto
dotnet build

# Executar testes
dotnet test

# Testes com detalhes
dotnet test --verbosity detailed
```

**Resultado**: ✅ 47 testes passed (0 failed)

## 🚀 Setup e Execução

### Pré-requisitos
- .NET 8 SDK
- PostgreSQL 12+
- Docker (opcional, para PostgreSQL em container)

### Configuração do Banco de Dados

1. **Opção 1: PostgreSQL local**
   ```bash
   # Crie um banco de dados
   createdb portfolio_manager
   ```

2. **Opção 2: Docker**
   ```bash
   docker run --name postgres_portfolio -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:latest
   docker exec postgres_portfolio createdb -U postgres portfolio_manager
   ```

### Rodando a API

1. **Aplicar migrações** (quando implementadas)
   ```bash
   dotnet ef database update --project src/PortfolioManager.Infra --startup-project src/PortfolioManager.Api
   ```

2. **Executar API**
   ```bash
   cd src/PortfolioManager.Api
   dotnet run
   ```

3. **Swagger UI**: http://localhost:5000/swagger

## 📡 Endpoints da API

### Asset Transactions
- `POST /api/asset-transactions` - Criar transação
- `GET /api/asset-transactions` - Listar todas
- `GET /api/asset-transactions/{id}` - Por ID
- `GET /api/asset-transactions/ticker/{ticker}` - Por ticker

### Dividends
- `POST /api/dividends` - Criar dividendo
- `GET /api/dividends` - Listar todos
- `GET /api/dividends/{id}` - Por ID
- `GET /api/dividends/ticker/{ticker}` - Por ticker
- `GET /api/dividends/ticker/{ticker}/total` - Total por ticker

### Daily Prices
- `POST /api/daily-prices` - Criar preço
- `GET /api/daily-prices` - Listar todos
- `GET /api/daily-prices/{id}` - Por ID
- `GET /api/daily-prices/ticker/{ticker}` - Histórico por ticker
- `GET /api/daily-prices/ticker/{ticker}/range?startDate=2026-01-01&endDate=2026-12-31` - Por range de datas

## 📝 Exemplos de Uso

### Criar uma Transação de Ativo
```json
POST /api/asset-transactions
{
  "ticker": "AAPL",
  "operationSide": 0,
  "quantity": 100.5,
  "price": 150.75,
  "custody": "Broker XYZ"
}
```

### Criar um Dividendo
```json
POST /api/dividends
{
  "ticker": "AAPL",
  "paymentDate": "2026-05-20",
  "dividendValue": 0.50
}
```

### Criar um Preço Diário
```json
POST /api/daily-prices
{
  "ticker": "AAPL",
  "closingDate": "2026-05-24",
  "closingValue": 155.75
}
```

## 🔐 Validações Aplicadas

### CreateAssetTransactionCommand
- `[Required]` Ticker
- `[MaxLength(10)]` Ticker
- `[RegularExpression(@"^[A-Z0-9]+$")]` Ticker
- `[Required]` OperationSide
- `[Range(0.01, decimal.MaxValue)]` Quantity
- `[Range(0.01, decimal.MaxValue)]` Price
- `[Required]` Custody
- `[MaxLength(100)]` Custody

### CreateDividendCommand
- `[Required]` Ticker
- `[MaxLength(10)]` Ticker
- `[Required]` PaymentDate (validação ≤ hoje no Handler)
- `[Range(0.01, decimal.MaxValue)]` DividendValue

### CreateDailyPriceCommand
- `[Required]` Ticker
- `[MaxLength(10)]` Ticker
- `[Required]` ClosingDate (validação ≤ hoje no Handler)
- `[Range(0.01, decimal.MaxValue)]` ClosingValue

## 🎯 Próximas Fases (Not Implemented)

1. **Autenticação/Autorização**: JWT, OAuth2
2. **Múltiplas Carteiras**: Suporte a múltiplos usuários e portfolios
3. **Integração com Provedores de Preços**: Yahoo Finance, Google Finance
4. **Relatórios e Analytics**: Ganhos/perdas, diversificação
5. **Frontend React**: Dashboards, gráficos
6. **Notificações**: Email, SMS para eventos
7. **API GraphQL**: Alternativa ao REST

## 📚 Estrutura de Pastas

```
PortfolioManager/
├── src/
│   ├── PortfolioManager.Domain/
│   │   ├── Entities/
│   │   ├── Commands/
│   │   ├── Handlers/
│   │   ├── Repositories/
│   │   ├── Results/
│   │   ├── Enums/
│   │   └── PortfolioManager.Domain.csproj
│   ├── PortfolioManager.Infra/
│   │   ├── Persistence/
│   │   │   ├── Contexts/
│   │   │   └── Repositories/
│   │   ├── ExternalServices/
│   │   └── PortfolioManager.Infra.csproj
│   ├── PortfolioManager.Api/
│   │   ├── Controllers/
│   │   ├── appsettings.json
│   │   ├── Program.cs
│   │   └── PortfolioManager.Api.csproj
│   └── PortfolioManager.Tests/
│       ├── Fakes/
│       ├── Unit/
│       │   ├── Domain/
│       │   └── Handlers/
│       └── PortfolioManager.Tests.csproj
├── PortfolioManager.sln
└── README.md
```

## 📄 Licença

Interno - Portfolio Manager System

## 🤝 Contribuindo

Este é um projeto em desenvolvimento. Para mudanças, favor seguir o padrão DDD e os testes unitários.

---

**Versão**: 1.0.0  
**Data**: Mai 2026  
**Framework**: .NET 8  
**Banco de Dados**: PostgreSQL  
**Testes**: xUnit (47 testes)
