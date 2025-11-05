# Moneif - API Backend Specification

## Visão Geral
API RESTful para gestão financeira com autenticação por código de convite.

## Base URL
```
https://api.moneif.com/v1
```

## Autenticação
**Header:** `Authorization: Bearer {invite_code}`
- Código de convite validado em cada requisição
- Sem sessões ou tokens JWT (simplicidade)

---

## Endpoints

### 1. Autenticação

#### `POST /auth/validate`
Valida código de convite.

**Request:**
```json
{
  "code": "MONEIF2025"
}
```

**Response 200:**
```json
{
  "valid": true,
  "userId": "user_123"
}
```

**Response 401:**
```json
{
  "valid": false,
  "message": "Código inválido"
}
```

---

### 2. Transações

#### `GET /transactions?year={year}&month={month}`
Lista transações de um mês específico.

**Query Params:**
- `year`: Ano (ex: 2025)
- `month`: Mês 0-11 (ex: 10 = novembro)

**Response 200:**
```json
{
  "transactions": [
    {
      "id": "txn_abc123",
      "description": "Jantar restaurante",
      "amount": 250.00,
      "type": "EXPENSE", // ou "INCOME"
      "date": "2025-11-05T00:00:00Z",
      "category": "Alimentação", // opcional
      "createdAt": "2025-11-05T10:30:00Z"
    }
  ],
  "total": 1
}
```

#### `POST /transactions`
Cria nova transação.

**Request:**
```json
{
  "description": "Salário",
  "amount": 10000.00,
  "type": "INCOME",
  "date": "2025-11-01T00:00:00Z",
  "category": "Renda" // opcional
}
```

**Response 201:**
```json
{
  "id": "txn_xyz789",
  "description": "Salário",
  "amount": 10000.00,
  "type": "INCOME",
  "date": "2025-11-01T00:00:00Z",
  "category": "Renda",
  "createdAt": "2025-11-05T14:20:00Z"
}
```

#### `DELETE /transactions/{id}`
Remove transação.

**Response 204:** (No Content)

---

### 3. Saldo Mensal (Otimizado)

#### `GET /balance/monthly?year={year}&month={month}`
Retorna saldo acumulado de TODOS os meses anteriores + transações do mês atual.

**Otimização:** Backend calcula saldo acumulado até o mês anterior e retorna junto com transações do mês atual. Frontend faz cálculo diário localmente.

**Response 200:**
```json
{
  "previousBalance": 25430.50, // Saldo acumulado até fim do mês anterior
  "currentMonth": {
    "year": 2025,
    "month": 10,
    "transactions": [
      {
        "id": "txn_001",
        "description": "Salário",
        "amount": 10000.00,
        "type": "INCOME",
        "date": "2025-11-01T00:00:00Z",
        "category": "Renda"
      },
      {
        "id": "txn_002",
        "description": "Aluguel",
        "amount": 2000.00,
        "type": "EXPENSE",
        "date": "2025-11-05T00:00:00Z",
        "category": "Moradia"
      }
    ]
  }
}
```

**Lógica:**
1. Backend soma TODAS as transações desde o início até o último dia do mês anterior
2. Retorna esse saldo como `previousBalance`
3. Retorna transações do mês atual
4. Frontend calcula dia-a-dia: `saldoDia = previousBalance + soma(transações até o dia)`

---

### 4. Configurações

#### `GET /settings`
Retorna configurações do usuário.

**Response 200:**
```json
{
  "excellentThreshold": 10000,
  "goodThreshold": 8000,
  "poorThreshold": 6000,
  "theme": "dark" // "light" ou "dark"
}
```

#### `PUT /settings`
Atualiza configurações.

**Request:**
```json
{
  "excellentThreshold": 12000,
  "goodThreshold": 9000,
  "poorThreshold": 7000,
  "theme": "light"
}
```

**Response 200:**
```json
{
  "excellentThreshold": 12000,
  "goodThreshold": 9000,
  "poorThreshold": 7000,
  "theme": "light",
  "updatedAt": "2025-11-05T15:00:00Z"
}
```

---

## Modelo de Dados

### Transaction
```typescript
{
  id: string;              // UUID
  userId: string;          // Associado ao código de convite
  description: string;     // max 255 chars
  amount: number;          // Decimal(10,2) - sempre positivo
  type: "INCOME" | "EXPENSE";
  date: string;            // ISO 8601 (UTC)
  category?: string;       // opcional, max 100 chars
  createdAt: string;       // ISO 8601 (UTC)
  updatedAt: string;       // ISO 8601 (UTC)
}
```

### Settings
```typescript
{
  id: string;
  userId: string;
  excellentThreshold: number;  // Decimal(10,2)
  goodThreshold: number;       // Decimal(10,2)
  poorThreshold: number;       // Decimal(10,2)
  theme: "light" | "dark";
  createdAt: string;
  updatedAt: string;
}
```

### User (Simplificado)
```typescript
{
  id: string;
  inviteCode: string;     // Único, indexed
  createdAt: string;
}
```

---

## Regras de Negócio

1. **Transações:**
   - `amount` sempre positivo (tipo determina débito/crédito)
   - `date` não pode ser futuro além de 1 ano
   - Soft delete (marcar como deletado, não remover)

2. **Settings:**
   - `excellentThreshold > goodThreshold > poorThreshold >= 0`
   - Um registro por usuário (upsert)

3. **Autenticação:**
   - Código de convite case-insensitive
   - Validar em cada request via header
   - Rate limit: 100 req/min por código

---

## Índices Recomendados

```sql
-- Transactions
CREATE INDEX idx_transactions_user_date ON transactions(user_id, date DESC);
CREATE INDEX idx_transactions_user_month ON transactions(user_id, YEAR(date), MONTH(date));

-- Users
CREATE UNIQUE INDEX idx_users_invite_code ON users(UPPER(invite_code));

-- Settings
CREATE UNIQUE INDEX idx_settings_user ON settings(user_id);
```

---

## Otimizações Backend

1. **Cache do saldo acumulado:**
   - Calcular `previousBalance` uma vez por mês
   - Armazenar em cache (Redis) com chave `balance:{userId}:{year}:{month}`
   - Invalidar ao criar/deletar transação de meses anteriores

2. **Paginação:**
   - Limite de 1000 transações por request
   - Se necessário, adicionar `?limit=100&offset=0`

3. **Batch Operations:**
   - Endpoint futuro: `POST /transactions/batch` para importar múltiplas transações

4. **Webhook (opcional):**
   - Notificar frontend via WebSocket quando transação é criada/deletada

---

## Códigos de Status

- `200` OK
- `201` Created
- `204` No Content
- `400` Bad Request (validação falhou)
- `401` Unauthorized (código inválido)
- `404` Not Found
- `422` Unprocessable Entity (lógica de negócio falhou)
- `429` Too Many Requests
- `500` Internal Server Error

---

## Exemplo de Fluxo Completo

1. **Login:**
   ```
   POST /auth/validate
   { "code": "MONEIF2025" }
   → userId: "user_123"
   ```

2. **Carregar mês atual:**
   ```
   GET /balance/monthly?year=2025&month=10
   Authorization: Bearer MONEIF2025
   → previousBalance + transactions
   ```

3. **Criar transação:**
   ```
   POST /transactions
   Authorization: Bearer MONEIF2025
   { "description": "...", "amount": 100, "type": "EXPENSE", ... }
   → transaction criada
   ```

4. **Atualizar settings:**
   ```
   PUT /settings
   { "excellentThreshold": 15000, ... }
   → settings atualizadas
   ```

---

## Stack Recomendada

- **Framework:** Node.js (Express/Fastify) ou Python (FastAPI)
- **Database:** PostgreSQL 15+
- **Cache:** Redis (saldo acumulado)
- **Deploy:** Docker + AWS/GCP/Vercel

---

## Segurança

- HTTPS obrigatório
- Rate limiting por IP e por código
- Validação de entrada (Zod/Joi)
- SQL injection protection (ORM ou prepared statements)
- CORS configurado apenas para domínio do frontend
