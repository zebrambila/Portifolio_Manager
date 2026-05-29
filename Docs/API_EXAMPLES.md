# 🧪 Exemplos de Teste dos Endpoints

Exemplos de requisições HTTP usando `curl` para testar a API Portfolio Manager Backend.

## 📡 Base URL
```
http://localhost:5000
https://localhost:7000 (com SSL)
```

## 📌 Asset Transactions

### 1. Criar uma Transação de Ativo

```bash
# Compra (OperationSide: 0)
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 0,
    "quantity": 100.50,
    "price": 150.75,
    "custody": "Broker XYZ"
  }' | jq

# Venda (OperationSide: 1)
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 1,
    "quantity": 50.25,
    "price": 160.00,
    "custody": "Broker XYZ"
  }' | jq
```

**Resposta esperada** (201 Created):
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "ticker": "AAPL",
  "operationSide": 0,
  "quantity": 100.50,
  "price": 150.75,
  "financialValue": 15150.875,
  "custody": "Broker XYZ",
  "createdAt": "2026-05-24T14:30:00Z",
  "updatedAt": "2026-05-24T14:30:00Z",
  "createdBy": null,
  "isDeleted": false
}
```

### 2. Listar Todas as Transações

```bash
curl -X GET http://localhost:5000/api/asset-transactions | jq
```

**Resposta esperada** (200 OK):
```json
[
  {
    "id": "...",
    "ticker": "AAPL",
    "operationSide": 0,
    ...
  }
]
```

### 3. Obter Transação por ID

```bash
curl -X GET http://localhost:5000/api/asset-transactions/a1b2c3d4-e5f6-7890-abcd-ef1234567890 | jq
```

### 4. Listar Transações por Ticker

```bash
curl -X GET http://localhost:5000/api/asset-transactions/ticker/AAPL | jq
```

**Resposta esperada**:
```json
[
  { "ticker": "AAPL", "operationSide": 0, ... },
  { "ticker": "AAPL", "operationSide": 1, ... }
]
```

---

## 💰 Dividends

### 1. Criar um Dividendo

```bash
curl -X POST http://localhost:5000/api/dividends \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "paymentDate": "2026-05-20",
    "dividendValue": 0.75
  }' | jq
```

**Resposta esperada** (201 Created):
```json
{
  "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "ticker": "AAPL",
  "paymentDate": "2026-05-20T00:00:00Z",
  "dividendValue": 0.75,
  "createdAt": "2026-05-24T14:35:00Z",
  "updatedAt": "2026-05-24T14:35:00Z",
  "createdBy": null,
  "isDeleted": false
}
```

**⚠️ Possível Erro** (400 Bad Request):
```json
{
  "success": false,
  "errors": ["Ticker UNKNOWN does not have any buy transaction"]
}
```
Solução: Primeiro criar uma transação BUY para o ticker.

### 2. Listar Todos os Dividendos

```bash
curl -X GET http://localhost:5000/api/dividends | jq
```

### 3. Listar Dividendos por Ticker

```bash
curl -X GET http://localhost:5000/api/dividends/ticker/AAPL | jq
```

### 4. Obter Total de Dividendos por Ticker

```bash
curl -X GET http://localhost:5000/api/dividends/ticker/AAPL/total | jq
```

**Resposta esperada**:
```json
{
  "ticker": "AAPL",
  "totalDividends": 2.25,
  "currency": "USD"
}
```

---

## 📈 Daily Prices

### 1. Criar um Preço Diário

```bash
curl -X POST http://localhost:5000/api/daily-prices \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "closingDate": "2026-05-24",
    "closingValue": 155.50
  }' | jq
```

**Resposta esperada** (201 Created):
```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
  "ticker": "AAPL",
  "closingDate": "2026-05-24T00:00:00Z",
  "closingValue": 155.50,
  "createdAt": "2026-05-24T14:40:00Z",
  "updatedAt": "2026-05-24T14:40:00Z",
  "createdBy": null,
  "isDeleted": false
}
```

**⚠️ Possível Erro** (400 Bad Request):
```json
{
  "success": false,
  "errors": ["A price for ticker AAPL on date 2026-05-24 already exists"]
}
```
Solução: Use outra data ou ticker diferente.

### 2. Listar Todos os Preços

```bash
curl -X GET http://localhost:5000/api/daily-prices | jq
```

### 3. Listar Preços por Ticker

```bash
curl -X GET http://localhost:5000/api/daily-prices/ticker/AAPL | jq
```

### 4. Listar Preços por Range de Datas

```bash
# Último 30 dias
curl -X GET "http://localhost:5000/api/daily-prices/ticker/AAPL/range?startDate=2026-04-25&endDate=2026-05-24" | jq

# Último trimestre
curl -X GET "http://localhost:5000/api/daily-prices/ticker/AAPL/range?startDate=2026-02-24&endDate=2026-05-24" | jq
```

**Resposta esperada**:
```json
[
  {
    "ticker": "AAPL",
    "closingDate": "2026-05-20T00:00:00Z",
    "closingValue": 153.75
  },
  {
    "ticker": "AAPL",
    "closingDate": "2026-05-21T00:00:00Z",
    "closingValue": 154.50
  },
  {
    "ticker": "AAPL",
    "closingDate": "2026-05-24T00:00:00Z",
    "closingValue": 155.50
  }
]
```

---

## ❌ Validações e Erros Comuns

### 1. Campo Obrigatório Ausente

```bash
# Falta "ticker"
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "quantity": 100,
    "price": 150.75,
    "custody": "Broker"
  }' | jq
```

**Resposta** (400 Bad Request):
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Ticker": ["The Ticker field is required."]
  }
}
```

### 2. Valores Fora do Range

```bash
# Quantidade negativa
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 0,
    "quantity": -50,
    "price": 150.75,
    "custody": "Broker"
  }' | jq
```

**Resposta** (400 Bad Request):
```json
{
  "status": 400,
  "errors": {
    "Quantity": ["The field Quantity must be between 0.01 and 7.9228162514264337593543950335."]
  }
}
```

### 3. Ticker Inválido

```bash
# Ticker com caracteres inválidos
curl -X POST http://localhost:5000/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "aap@l",
    "operationSide": 0,
    "quantity": 100,
    "price": 150.75,
    "custody": "Broker"
  }' | jq
```

**Resposta** (400 Bad Request):
```json
{
  "status": 400,
  "errors": {
    "Ticker": ["The Ticker field must match the pattern ^[A-Z0-9]+$."]
  }
}
```

### 4. Data Futura

```bash
# Preço com data futura
curl -X POST http://localhost:5000/api/daily-prices \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "closingDate": "2099-12-31",
    "closingValue": 500
  }' | jq
```

**Resposta** (400 Bad Request):
```json
{
  "success": false,
  "errors": ["Closing date cannot be in the future"]
}
```

---

## 🔍 Teste Rápido (Script Bash)

Crie um arquivo `test_api.sh`:

```bash
#!/bin/bash

BASE_URL="http://localhost:5000"

echo "=== Criando Asset Transaction ==="
TRANSACTION=$(curl -s -X POST $BASE_URL/api/asset-transactions \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "operationSide": 0,
    "quantity": 100,
    "price": 150.75,
    "custody": "Test Broker"
  }')

echo $TRANSACTION | jq
TRANSACTION_ID=$(echo $TRANSACTION | jq -r '.id')

echo -e "\n=== Criando Dividendo ==="
curl -s -X POST $BASE_URL/api/dividends \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "paymentDate": "2026-05-20",
    "dividendValue": 0.75
  }' | jq

echo -e "\n=== Criando Daily Price ==="
curl -s -X POST $BASE_URL/api/daily-prices \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL",
    "closingDate": "2026-05-24",
    "closingValue": 155.50
  }' | jq

echo -e "\n=== Listando Transações ==="
curl -s -X GET $BASE_URL/api/asset-transactions | jq

echo -e "\n=== Total de Dividendos ==="
curl -s -X GET $BASE_URL/api/dividends/ticker/AAPL/total | jq

echo -e "\n=== Preços por Range ==="
curl -s -X GET "$BASE_URL/api/daily-prices/ticker/AAPL/range?startDate=2026-05-01&endDate=2026-05-24" | jq
```

**Executar:**
```bash
bash test_api.sh
```

---

## 📊 Teste com Postman

1. Importe para Postman: https://www.postman.com/
2. Crie Collection: Portfolio Manager API
3. Configure ambiente: `{{base_url}}` = `http://localhost:5000`
4. Importe os exemplos acima como requests

---

## 💡 Dicas

- Adicione `-i` para ver headers: `curl -i http://localhost:5000/api/...`
- Adicione `| jq .` para formatar JSON: `curl ... | jq .`
- Use variáveis: `ID=$(curl ... | jq -r '.id')`
- Teste SSL: `curl -k https://localhost:7000/...`

---

**Versão**: 1.0  
**Data**: Mai 2026  
**Framework**: ASP.NET Core 8.0
