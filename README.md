# Moneif API

API backend para gestão financeira com autenticação por código de convite, desenvolvida em .NET 9 seguindo Clean Architecture.

## 🏗️ Arquitetura

O projeto segue Clean Architecture simplificada com 4 camadas:

- **MoneifApi.Domain**: Entidades de domínio e enums
- **MoneifApi.Application**: Casos de uso, interfaces e DTOs
- **MoneifApi.Infrastructure**: Implementação de repositórios e acesso a dados
- **MoneifApi.Api**: Controllers REST e middleware

## 🚀 Tecnologias

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core 9
- PostgreSQL
- Swagger/OpenAPI
- FluentValidation

## 📝 Endpoints Implementados

### Autenticação
- `POST /api/v1/auth/validate` - Valida código de convite

### Transações
- `GET /api/v1/transactions?year={year}&month={month}` - Lista transações do mês
- `POST /api/v1/transactions` - Cria nova transação
- `DELETE /api/v1/transactions/{id}` - Remove transação

### Saldo Mensal
- `GET /api/v1/balance/monthly?year={year}&month={month}` - Saldo otimizado

### Configurações
- `GET /api/v1/settings` - Obtém configurações do usuário
- `PUT /api/v1/settings` - Atualiza configurações

## 🔑 Autenticação

A API usa códigos de convite no header `Authorization: Bearer {código}`. 

**Códigos válidos pré-configurados:**
- `MONEIF2025`
- `ADMIN123`
- `DEMO2025`

## ⚙️ Configuração e Execução

### 1. Pré-requisitos
- .NET 9 SDK
- PostgreSQL

### 2. Configurar banco de dados

Edite a string de conexão no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=moneif_db;Username=postgres;Password=postgres"
  }
}
```

### 3. Executar a API

```bash
cd MoneifApi.Api
dotnet run
```

A API estará disponível em:
- Swagger UI: `https://localhost:5001`
- API: `https://localhost:5001/api/v1/`

O banco de dados será criado automaticamente no primeiro uso (desenvolvimento).

## 📊 Exemplos de Uso

### 1. Validar código de convite

```bash
curl -X POST "https://localhost:5001/api/v1/auth/validate" \
  -H "Content-Type: application/json" \
  -d '{"code": "MONEIF2025"}'
```

### 2. Criar transação

```bash
curl -X POST "https://localhost:5001/api/v1/transactions" \
  -H "Authorization: Bearer MONEIF2025" \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Salário",
    "amount": 5000.00,
    "type": "INCOME",
    "date": "2025-11-01T00:00:00Z",
    "category": "Renda"
  }'
```

### 3. Listar transações do mês

```bash
curl -X GET "https://localhost:5001/api/v1/transactions?year=2025&month=10" \
  -H "Authorization: Bearer MONEIF2025"
```

### 4. Obter saldo mensal

```bash
curl -X GET "https://localhost:5001/api/v1/balance/monthly?year=2025&month=10" \
  -H "Authorization: Bearer MONEIF2025"
```

## 🏛️ Estrutura do Banco de Dados

### Users
- `Id` (string, PK)
- `InviteCode` (string, unique)
- `CreatedAt`, `UpdatedAt` (datetime)

### Transactions
- `Id` (string, PK)
- `UserId` (string, FK)
- `Description` (string, max 255)
- `Amount` (decimal 10,2)
- `Type` (enum: Income/Expense)
- `Date` (datetime)
- `Category` (string, opcional, max 100)
- `IsDeleted` (bool, soft delete)
- `CreatedAt`, `UpdatedAt` (datetime)

### Settings
- `Id` (string, PK)
- `UserId` (string, FK, unique)
- `ExcellentThreshold`, `GoodThreshold`, `PoorThreshold` (decimal 10,2)
- `Theme` (enum: Light/Dark)
- `CreatedAt`, `UpdatedAt` (datetime)

## 🎯 Funcionalidades Implementadas

### Regras de Negócio
- ✅ Transações sempre com valor positivo (tipo determina débito/crédito)
- ✅ Data não pode ser superior a 1 ano no futuro
- ✅ Soft delete nas transações
- ✅ Validação de thresholds: excellent > good > poor >= 0
- ✅ Um registro de settings por usuário (upsert)

### Otimizações
- ✅ Query otimizada para saldo mensal (previousBalance + transações atuais)
- ✅ Índices no banco para performance
- ✅ Global query filter para soft delete

### Segurança
- ✅ Middleware de autenticação personalizado
- ✅ Validação de entrada com FluentValidation
- ✅ Tratamento global de exceções
- ✅ CORS configurado

### Documentação
- ✅ Swagger com exemplos
- ✅ Documentação XML nos controllers
- ✅ Esquema de segurança no Swagger

## 📁 Estrutura do Projeto

```
moneif-api/
├── MoneifApi.Domain/
│   ├── Common/BaseEntity.cs
│   ├── Entities/[User, Transaction, Settings].cs
│   └── Enums/[TransactionType, Theme].cs
├── MoneifApi.Application/
│   ├── DTOs/ApiModels.cs
│   ├── Interfaces/I[Auth, Transaction, Balance, Settings]Service.cs
│   ├── Services/[Auth, Transaction, Balance, Settings]Service.cs
│   └── Validators/RequestValidators.cs
├── MoneifApi.Infrastructure/
│   ├── Data/ApplicationDbContext.cs
│   └── Repositories/[User, Transaction, Settings]Repository.cs
└── MoneifApi.Api/
    ├── Controllers/[Auth, Transactions, Balance, Settings]Controller.cs
    ├── Middleware/[InviteCodeAuthentication, GlobalExceptionHandler]Middleware.cs
    ├── Attributes/RequireInviteCodeAttribute.cs
    └── Program.cs
```

## 🔧 Próximos Passos (Opcionais)

- [ ] Cache Redis para saldos acumulados
- [ ] Rate limiting por IP/código
- [ ] Paginação nas transações
- [ ] WebSocket para notificações em tempo real
- [ ] Batch operations para importação
- [ ] Métricas e logging estruturado
- [ ] Testes unitários e integração
- [ ] Docker containerização

---

**Desenvolvido seguindo princípios SOLID e Clean Code** 🚀