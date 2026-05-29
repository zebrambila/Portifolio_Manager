# ⚡ QuickStart - Portfolio Manager Backend

Comece em **5 minutos**!

## 🚀 1. Verificar Status Atual

```bash
cd C:\Repos\InvestimentPortifolio

# Ver status
dotnet build
dotnet test
```

**Esperado**: ✅ Build succeeded, ✅ 47/47 tests passed

---

## 🗄️ 2. Setup Database (PostgreSQL)

### Opção A: PostgreSQL já instalado

```bash
# Criar banco
createdb portfolio_manager

# Criar usuário (se necessário)
psql -U postgres -c "ALTER USER postgres WITH PASSWORD 'postgres';"
```

### Opção B: Docker

```bash
docker run --name postgres_portfolio \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=portfolio_manager \
  -p 5432:5432 \
  -d postgres:latest
```

### Opção C: Windows + pgAdmin

1. Baixe pgAdmin: https://www.pgadmin.org/
2. Abra pgAdmin
3. Create Database: `portfolio_manager`
4. Crie usuário: postgres / postgres

---

## 📦 3. Aplicar Migrações

```bash
# Instalar EF CLI (primeira vez)
dotnet tool install --global dotnet-ef

# Gerar migração inicial
cd C:\Repos\InvestimentPortifolio
dotnet ef migrations add InitialCreate \
  --project src/PortfolioManager.Infra \
  --startup-project src/PortfolioManager.Api

# Aplicar ao banco
dotnet ef database update \
  --project src/PortfolioManager.Infra \
  --startup-project src/PortfolioManager.Api
```

**Esperado**: Database up to date

---

## ▶️ 4. Executar API

```bash
cd src/PortfolioManager.Api
dotnet run
```

**Esperado**:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to stop.
```

---

## 🧪 5. Testar Endpoints (Escolha Um)

### Opção A: Swagger UI (Recomendado)

Abra no navegador: **http://localhost:5000/swagger**

- Clique em "Try it out"
- Preencha os dados
- Execute!

### Opção B: cURL (Terminal)

```bash
# Criar Asset Transaction
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 0,
    "quantity": 100,
    "price": 150.75,
    "custody": "Broker XYZ"
  }' | jq

# Listar
curl http://localhost:5000/api/asset-transactions | jq

# Total de dividendos (se existirem)
curl http://localhost:5000/api/dividends/ticker/AAPL/total | jq
```

### Opção C: Postman

1. Baixe Postman: https://www.postman.com/
2. Create new request
3. URL: `http://localhost:5000/api/asset-transactions`
4. Method: POST
5. Body (raw JSON):
```json
{
  "ticker": "AAPL",
  "operationSide": 0,
  "quantity": 100,
  "price": 150.75,
  "custody": "Broker XYZ"
}
```
6. Send!

---

## 📊 Respostas Esperadas

### ✅ Sucesso (201 Created)
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "ticker": "AAPL",
  "operationSide": 0,
  "quantity": 100,
  "price": 150.75,
  "financialValue": 15075,
  "custody": "Broker XYZ",
  "createdAt": "2026-05-24T14:30:00Z"
}
```

### ❌ Erro (400 Bad Request)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "status": 400,
  "errors": {
    "Ticker": ["The Ticker field is required."]
  }
}
```

---

## 🔄 Fluxo Completo (3 Passos)

### 1. Criar Transação (BUY)

```bash
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 0,
    "quantity": 100,
    "price": 150.50,
    "custody": "Broker1"
  }' | jq '.id'
# Resultado: a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

### 2. Criar Dividendo (requer BUY acima)

```bash
curl -X POST http://localhost:5000/api/dividends \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "paymentDate": "2026-05-20",
    "dividendValue": 0.75
  }' | jq
```

### 3. Criar Preço Diário (histórico)

```bash
curl -X POST http://localhost:5000/api/daily-prices \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "closingDate": "2026-05-24",
    "closingValue": 155.50
  }' | jq
```

### 4. Verificar Total

```bash
curl http://localhost:5000/api/dividends/ticker/AAPL/total | jq
# {
#   "ticker": "AAPL",
#   "totalDividends": 0.75
# }
```

---

## 📁 Principais Arquivos

| Arquivo | Propósito |
|---------|----------|
| `src/PortfolioManager.Api/Program.cs` | Configuração DI |
| `src/PortfolioManager.Api/appsettings.json` | Connection string |
| `src/PortfolioManager.Domain/Entities/` | Domain models |
| `src/PortfolioManager.Infra/Persistence/PortfolioManagerDbContext.cs` | EF Core mappings |
| `src/PortfolioManager.Tests/` | Testes unitários |

---

## 🆘 Troubleshooting Rápido

### ❌ "Connection refused"
**Solução**: PostgreSQL não está rodando
```bash
# Verificar
pg_isready -h localhost -p 5432

# Windows: Iniciar PostgreSQL
net start postgresql-x64-15
```

### ❌ "Database does not exist"
**Solução**: Banco não foi criado
```bash
createdb portfolio_manager
```

### ❌ "Build failed"
**Solução**: Restaurar packages
```bash
dotnet restore
dotnet build
```

### ❌ "No migrations found"
**Solução**: Gerar migrações (veja seção 3)
```bash
dotnet ef migrations add InitialCreate ...
```

### ❌ "Tests failing"
**Solução**: Executar com detalhes
```bash
dotnet test --verbosity detailed
```

---

## 📚 Documentação Completa

- **Arquitetura**: [README.md](README.md)
- **Setup BD**: [DATABASE_SETUP.md](DATABASE_SETUP.md)
- **API Exemplos**: [API_EXAMPLES.md](API_EXAMPLES.md)
- **Sumário**: [EXECUTIVE_SUMMARY.md](EXECUTIVE_SUMMARY.md)

---

## ✅ Checklist

- [ ] .NET 8 instalado
- [ ] PostgreSQL rodando
- [ ] `dotnet build` executado com sucesso
- [ ] `dotnet test` - 47 testes passando
- [ ] Banco criado
- [ ] Migrações aplicadas
- [ ] API rodando em http://localhost:5000
- [ ] Swagger acessível
- [ ] Teste POST bem-sucedido

---

## 🎉 Pronto!

Quando tudo estiver funcionando, você pode:

✅ Criar transações de ativos
✅ Registrar dividendos
✅ Armazenar histórico de preços
✅ Consultar dados agregados
✅ Rodar testes localmente

---

**Tempo total esperado**: 5-10 minutos
**Status**: Pronto para produção
**Suporte**: Ver documentação completa
