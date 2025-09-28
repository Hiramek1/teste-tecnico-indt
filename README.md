# Sistema de Gestão de Propostas e Contratação de Seguros

Este projeto implementa uma plataforma de seguros baseada em microserviços utilizando Arquitetura Hexagonal (Ports & Adapters), desenvolvida como parte do desafio técnico INDT.

## 🏗️ Arquitetura

### Diagrama da Arquitetura

```mermaid
graph TB
    subgraph "Cliente"
        UI[Swagger UI / Postman / cURL]
    end

    subgraph "PropostaService - :5001"
        subgraph "Hexagonal Architecture"
            PA_API[🌐 Proposta API<br/>Controllers]
            PA_APP[📋 Application<br/>Use Cases / Handlers]
            PA_DOM[🏛️ Domain<br/>Entities / Business Rules]
            PA_INFRA[🔧 Infrastructure<br/>Data Access / External]
        end
        PA_DB[(🗄️ PostgreSQL<br/>proposta_db<br/>:5434)]
    end

    subgraph "ContratacaoService - :5002"
        subgraph "Hexagonal Architecture "
            CA_API[🌐 Contratacao API<br/>Controllers]
            CA_APP[📋 Application<br/>Use Cases / Handlers]
            CA_DOM[🏛️ Domain<br/>Entities / Business Rules]
            CA_INFRA[🔧 Infrastructure<br/>Data Access / External]
        end
        CA_DB[(🗄️ PostgreSQL<br/>contratacao_db<br/>:5433)]
    end

    subgraph "Docker Infrastructure"
        LB_P[🐳 Liquibase<br/>PropostaService<br/>Migrations]
        LB_C[🐳 Liquibase<br/>ContratacaoService<br/>Migrations]
    end

    %% External connections
    UI -->|HTTP Requests| PA_API
    UI -->|HTTP Requests| CA_API

    %% PropostaService internal flow
    PA_API --> PA_APP
    PA_APP --> PA_DOM
    PA_APP --> PA_INFRA
    PA_INFRA --> PA_DB

    %% ContratacaoService internal flow
    CA_API --> CA_APP
    CA_APP --> CA_DOM
    CA_APP --> CA_INFRA
    CA_INFRA --> CA_DB

    %% Service-to-service communication
    CA_INFRA -.->|HTTP GET<br/>localhost:5001<br/>Validate Proposal| PA_API

    %% Database migrations
    LB_P --> PA_DB
    LB_C --> CA_DB

    %% Styling
    classDef apiLayer fill:#e1f5fe
    classDef appLayer fill:#f3e5f5
    classDef domainLayer fill:#fff3e0
    classDef infraLayer fill:#e8f5e8
    classDef database fill:#fce4ec
    classDef external fill:#f1f8e9

    class PA_API,CA_API apiLayer
    class PA_APP,CA_APP appLayer
    class PA_DOM,CA_DOM domainLayer
    class PA_INFRA,CA_INFRA infraLayer
    class PA_DB,CA_DB database
    class UI,LB_P,LB_C external
```

### Fluxo de Comunicação Entre Serviços

```mermaid
sequenceDiagram
    participant Client as 👤 Cliente
    participant ContAPI as 🔵 ContratacaoService<br/>:5002
    participant PropAPI as 🟢 PropostaService<br/>:5001
    participant ContDB as 🗄️ contratacao_db
    participant PropDB as 🗄️ proposta_db

    Note over Client,PropDB: Fluxo de Criação de Contratação

    Client->>ContAPI: POST /v1/Contratacoes/Criar<br/>{propostaId, valorPremio, ...}

    ContAPI->>PropAPI: GET /v1/Propostas/Obter/{id}<br/>localhost:5001
    PropAPI->>PropDB: SELECT * FROM propostas WHERE id = ?
    PropDB-->>PropAPI: Proposta Data
    PropAPI-->>ContAPI: 200: {status: "Aprovada", ...}

    alt Proposta Aprovada
        ContAPI->>ContDB: INSERT INTO contratacoes
        ContDB-->>ContAPI: Contratação Criada
        ContAPI-->>Client: 201: Contratação criada com sucesso
    else Proposta Não Aprovada
        ContAPI-->>Client: 400: "Apenas propostas aprovadas podem ser contratadas"
    else Proposta Já Contratada
        ContAPI->>ContDB: SELECT * FROM contratacoes WHERE proposta_id = ?
        ContDB-->>ContAPI: Contratação Existente
        ContAPI-->>Client: 400: "Já existe uma contratação para esta proposta"
    end
```

O sistema é dividido em dois microserviços principais:

### PropostaService
Responsável por:
- ✅ Criar propostas de seguro
- ✅ Listar propostas existentes
- ✅ Alterar status da proposta (Em Análise, Aprovada, Rejeitada)
- ✅ Expor API REST para operações de proposta

### ContratacaoService
Responsável por:
- ✅ Contratar propostas aprovadas
- ✅ Armazenar informações da contratação
- ✅ Comunicar-se com PropostaService para verificar status
- ✅ Expor API REST para operações de contratação

## 🚀 Tecnologias Utilizadas

- **.NET 8** - Framework principal
- **PostgreSQL** - Banco de dados relacional
- **Entity Framework Core** - ORM para .NET
- **Liquibase** - Versionamento e migração de banco de dados
- **Docker & Docker Compose** - Containerização e orquestração
- **MediatR** - Padrão CQRS e mediação
- **FluentValidation** - Validação de dados
- **Swagger/OpenAPI** - Documentação das APIs
- **xUnit + FluentAssertions + Moq** - Framework de testes (129 testes implementados)
- **Arquitetura Hexagonal** - Padrão arquitetural
- **Clean Architecture** - Organização em camadas
- **DDD (Domain-Driven Design)** - Modelagem de domínio
- **SOLID Principles** - Princípios de desenvolvimento

## 📁 Estrutura do Projeto

```
DesafioINDT/
├── PropostaService/
│   ├── docker-compose.yml                      # Compose do PropostaService
│   ├── database/
│   │   └── changelog.yaml                      # Migrações Liquibase
│   ├── src/
│   │   ├── Bmg.Proposta.Api/                   # API Layer
│   │   ├── Bmg.Proposta.Application/           # Application Layer
│   │   ├── Bmg.Proposta.Domain/                # Domain Layer
│   │   ├── Bmg.Proposta.Infra.Config/          # Infrastructure Config
│   │   ├── Bmg.Proposta.Infra.Data/            # Data Access Layer
│   │   └── Bmg.Proposta.CrossCutting/          # Cross-cutting Concerns
│   └── tests/
│       └── Bmg.Proposta.UnitTests/             # Testes Unitários
├── ContratacaoService/
│   ├── docker-compose.yml                      # Compose do ContratacaoService
│   ├── database/
│   │   └── changelog.yaml                      # Migrações Liquibase
│   ├── src/
│   │   ├── Bmg.Contratacao.Api/                # API Layer
│   │   ├── Bmg.Contratacao.Application/        # Application Layer
│   │   ├── Bmg.Contratacao.Domain/             # Domain Layer
│   │   ├── Bmg.Contratacao.Infra.Config/       # Infrastructure Config
│   │   ├── Bmg.Contratacao.Infra.Data/         # Data Access Layer
│   │   └── Bmg.Contratacao.CrossCutting/       # Cross-cutting Concerns
│   └── tests/
│       └── Bmg.Contratacao.UnitTests/          # Testes Unitários
```

## 🐳 Execução com Docker (Recomendado)

### Pré-requisitos
- WSL2 ou Docker Desktop (Windows)
- Docker Compose (Linux)

### ⚠️ Importante: Configuração de Rede
Os serviços estão configurados com `network_mode: host` para comunicação direta via `localhost`. Execute cada serviço em seu próprio diretório:

### Executar serviços individualmente
```bash
# Clonar o repositório
git clone <repository-url>
cd DesafioINDT

# 1. Iniciar PropostaService primeiro
cd PropostaService
docker-compose up -d

# 2. Iniciar ContratacaoService
cd ../ContratacaoService
docker-compose up -d

# Verificar se ambos estão rodando
curl http://localhost:5001/Health
curl http://localhost:5002/Health
```

### Parar os serviços
```bash
# Parar PropostaService
cd PropostaService
docker-compose down

# Parar ContratacaoService
cd ../ContratacaoService
docker-compose down

# Remover volumes (dados do banco) se necessário
docker-compose down -v
```

## 🌐 Endpoints das APIs

### PropostaService - http://localhost:5001
- **🔗 Swagger UI**: [http://localhost:5001/swagger](http://localhost:5001/swagger)
- **📊 Health Check**: [http://localhost:5001/Health](http://localhost:5001/Health)
- **GET** `/v1/Propostas/Obter` - Listar todas as propostas
- **GET** `/v1/Propostas/Obter/{id}` - Obter proposta por ID
- **POST** `/v1/Propostas/Criar` - Criar nova proposta
- **PUT** `/v1/Propostas/Atualizar/{id}/status` - Atualizar status da proposta

### ContratacaoService - http://localhost:5002
- **🔗 Swagger UI**: [http://localhost:5002/swagger](http://localhost:5002/swagger)
- **📊 Health Check**: [http://localhost:5002/Health](http://localhost:5002/Health)
- **GET** `/v1/Contratacoes/Obter` - Listar todas as contratações
- **GET** `/v1/Contratacoes/Obter/{id}` - Obter contratação por ID
- **POST** `/v1/Contratacoes/Criar` - Contratar proposta aprovada

### 🔄 Comunicação Entre Serviços
O ContratacaoService comunica-se com o PropostaService via:
- **URL Interna**: `http://localhost:5001/v1/Propostas/Obter/{id}`
- **Validação**: Apenas propostas com status "Aprovada" podem ser contratadas

## 💾 Configuração dos Bancos de Dados

### PropostaService Database
- **Host**: localhost
- **Porta**: 5434
- **Database**: proposta_db
- **Username**: proposta_user
- **Password**: proposta_pass
- **Connection String**: `Host=localhost:5434;Database=proposta_db;Username=proposta_user;Password=proposta_pass`

### ContratacaoService Database
- **Host**: localhost
- **Porta**: 5433
- **Database**: contratacao_db
- **Username**: contratacao_user
- **Password**: contratacao_pass
- **Connection String**: `Host=localhost:5433;Database=contratacao_db;Username=contratacao_user;Password=contratacao_pass`

### 🔧 Configuração de Rede
- **Modo de Rede**: `network_mode: host`
- **Comunicação**: Serviços comunicam-se via `localhost`
- **PropostaService API**: `http://localhost:5001`
- **ContratacaoService API**: `http://localhost:5002`
- **Bancos PostgreSQL**: Expostos diretamente nas portas do host

## 🔄 Desenvolvimento Local (sem Docker)

### Pré-requisitos
- .NET 8 SDK
- PostgreSQL
- Configurar connection strings nos appsettings.json

### Compilar e Executar
```bash
# PropostaService
cd PropostaService/src
dotnet build Bmg.Proposta.sln
cd Bmg.Proposta.Api
dotnet run

# ContratacaoService
cd ContratacaoService/src
dotnet build Bmg.Contratacao.sln
cd Bmg.Contratacao.Api
dotnet run
```

## 🧪 Execução e Cobertura de Testes

### Estrutura dos Testes
O projeto implementa **129 testes unitários** para validar a lógica de negócio, validações e tratamento de erros.

#### Cobertura por Serviço
- **PropostaService**: 74 testes (Entities, Use Cases, Validators)
- **ContratacaoService**: 55 testes (Entities, Use Cases, Validators)

#### Camadas Cobertas
- **Domain Layer**: Entidades e regras de negócio
- **Application Layer**: CommandHandlers e QueryHandlers
- **Validation Layer**: FluentValidation customizado
- **Integration**: Comunicação entre serviços

### Comandos de Execução

#### Executar Todos os Testes
```bash
# Executar testes do PropostaService
cd PropostaService/tests/Bmg.Proposta.UnitTests
dotnet test

# Executar testes do ContratacaoService
cd ../../ContratacaoService/tests/Bmg.Contratacao.UnitTests
dotnet test

# Executar todos os testes de uma vez (do diretório raiz)
dotnet test PropostaService/tests/Bmg.Proposta.UnitTests/Bmg.Proposta.UnitTests.csproj
dotnet test ContratacaoService/tests/Bmg.Contratacao.UnitTests/Bmg.Contratacao.UnitTests.csproj
```

#### Executar com Cobertura de Código
```bash
# Cobertura básica
dotnet test --collect:"XPlat Code Coverage"

# Cobertura detalhada com ReportGenerator
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage/*/coverage.cobertura.xml" -targetdir:"./coverage/report" -reporttypes:Html

# Visualizar cobertura no navegador
start ./coverage/report/index.html
```

#### Executar Testes com Filtros
```bash
# Executar apenas testes específicos
dotnet test --filter "TestCategory=Unit"
dotnet test --filter "ClassName~Validator"
dotnet test --filter "TestMethod~Should_Have_Error"

# Executar testes com verbose
dotnet test --verbosity normal
```

### Tipos de Testes
- **Validators**: Validação de CPF, enums, campos obrigatórios, datas
- **Use Cases**: CommandHandlers e QueryHandlers
- **Entities**: Regras de negócio do domínio
- **Integration**: Comunicação entre serviços

### Executar Testes por Categoria
```bash
# Testes de validação
dotnet test --filter "ClassName~Validator"

# Testes de use cases
dotnet test --filter "ClassName~Handler"

# Testes de entidades
dotnet test --filter "ClassName~Entity"
```

### Resultados dos Testes
```bash
# PropostaService
Aprovado! – 74 testes passando

# ContratacaoService
Aprovado! – 55 testes passando
```

### Debugging de Testes
```bash
# Logs detalhados
dotnet test --logger "console;verbosity=detailed"

# Salvar resultados
dotnet test --logger "trx;LogFileName=test-results.trx"
```

## 📊 Schema do Banco de Dados

### Tabela: propostas
| Campo | Tipo | Descrição |
|-------|------|-----------|
| id | UUID | Identificador único |
| nome_segurado | VARCHAR(255) | Nome do segurado |
| cpf_segurado | VARCHAR(11) | CPF do segurado |
| valor_seguro | DECIMAL(15,2) | Valor do seguro |
| tipo_seguro | VARCHAR(100) | Tipo de seguro |
| status | VARCHAR(20) | Status da proposta |
| data_criacao | TIMESTAMP | Data de criação |
| data_atualizacao | TIMESTAMP | Data de atualização |

### Tabela: contratacoes
| Campo | Tipo | Descrição |
|-------|------|-----------|
| id | UUID | Identificador único |
| proposta_id | UUID | ID da proposta relacionada |
| numero_contrato | VARCHAR(50) | Número do contrato |
| data_contratacao | TIMESTAMP | Data da contratação |
| valor_premio | DECIMAL(15,2) | Valor do prêmio |
| status_contrato | VARCHAR(20) | Status do contrato |
| data_inicio_vigencia | DATE | Início da vigência |
| data_fim_vigencia | DATE | Fim da vigência |
| data_criacao | TIMESTAMP | Data de criação |
| data_atualizacao | TIMESTAMP | Data de atualização |

## 🧪 Padrões e Práticas Implementadas

- **Arquitetura Hexagonal (Ports & Adapters)**
- **Clean Architecture** - Separação clara entre camadas
- **Domain-Driven Design (DDD)** - Modelagem baseada no domínio
- **SOLID Principles** - Princípios de desenvolvimento
- **Repository Pattern** - Abstração da camada de dados
- **Dependency Injection** - Inversão de controle
- **Unit Testing** - Testes unitários com xUnit
- **API Documentation** - Swagger/OpenAPI
- **Database Migrations** - Liquibase para versionamento

## 🚦 Status dos Serviços

### Verificação de Status
```bash
# Health check das APIs
curl http://localhost:5001/Health
curl http://localhost:5002/Health

# Status dos containers individuais
cd PropostaService && docker-compose ps
cd ../ContratacaoService && docker-compose ps

# Logs dos serviços
cd PropostaService && docker-compose logs proposta-api
cd ../ContratacaoService && docker-compose logs contratacao-api
```

### 🧪 Teste de Comunicação Entre Serviços
```bash
# 1. Listar propostas disponíveis
curl http://localhost:5001/v1/Propostas/Obter

# 2. Criar uma nova proposta
curl -X POST http://localhost:5001/v1/Propostas/Criar \
  -H "Content-Type: application/json" \
  -d '{
    "nomeSegurado": "Maria Silva",
    "cpfSegurado": "12345678901",
    "valorSeguro": 75000,
    "tipoSeguro": 1
  }'

# 3. Tentar criar contratação (deve validar status da proposta)
curl -X POST http://localhost:5002/v1/Contratacoes/Criar \
  -H "Content-Type: application/json" \
  -d '{
    "propostaId": "550e8400-e29b-41d4-a716-446655440001",
    "valorPremio": 5000.00,
    "dataInicioVigencia": "2025-10-01T00:00:00Z",
    "dataFimVigencia": "2026-10-01T23:59:59Z"
  }'

# 4. Listar contratações criadas
curl http://localhost:5002/v1/Contratacoes/Obter
```

### 📊 Monitoramento
- **PropostaService**: ✅ Roda na porta 5001
- **ContratacaoService**: ✅ Roda na porta 5002
- **Comunicação**: ✅ Via localhost (universal)
- **Bancos**: ✅ PostgreSQL nas portas 5434 e 5433

## 🚨 Tratamento de Erros

### Middleware Customizado de Erros
O sistema utiliza um middleware customizado que retorna erros em formato JSON estruturado, facilitando o debugging e a integração.

### Tipos de Erro

#### 1. **Erro de Validação (ValidationError)**
```json
{
  "statusCode": 400,
  "message": "Nome do segurado é obrigatório",
  "details": "Erro de validação de parâmetros obrigatórios",
  "type": "ValidationError",
  "timestamp": "2025-09-28T14:30:00.000Z"
}
```

#### 2. **Erro de Regra de Negócio (BusinessRuleError)**
```json
{
  "statusCode": 400,
  "message": "Apenas propostas aprovadas podem ser contratadas",
  "details": "Operação inválida",
  "type": "BusinessRuleError",
  "timestamp": "2025-09-28T14:30:00.000Z"
}
```

#### 3. **Erro de Comunicação Externa (ExternalServiceError)**
```json
{
  "statusCode": 503,
  "message": "Erro de comunicação com serviço externo",
  "details": "Name or service not known (localhost:5001)",
  "type": "ExternalServiceError",
  "timestamp": "2025-09-28T14:30:00.000Z"
}
```

#### 4. **Erro de Validação Múltipla (FluentValidation)**
```json
{
  "statusCode": 400,
  "message": "Nome do segurado é obrigatório; CPF inválido",
  "details": "Erro de validação do FluentValidation",
  "type": "ValidationError",
  "validationErrors": [
    {"field": "NomeSegurado", "message": "Nome do segurado é obrigatório"},
    {"field": "CpfSegurado", "message": "CPF inválido"}
  ],
  "timestamp": "2025-09-28T14:30:00.000Z"
}
```

### Exemplos de Teste de Erros

#### Testar Erro de Validação
```bash
# Request inválido (sem nome)
curl -X POST http://localhost:5001/v1/Propostas/Criar \
  -H "Content-Type: application/json" \
  -d '{
    "nomeSegurado": "",
    "cpfSegurado": "12345678901",
    "valorSeguro": 50000,
    "tipoSeguro": 1
  }'
```

#### Testar Erro de Regra de Negócio
```bash
# Tentar contratar proposta não aprovada
curl -X POST http://localhost:5002/v1/Contratacoes/Criar \
  -H "Content-Type: application/json" \
  -d '{
    "propostaId": "550e8400-e29b-41d4-a716-446655440002",
    "valorPremio": 5000.00,
    "dataInicioVigencia": "2025-10-01T00:00:00Z",
    "dataFimVigencia": "2026-10-01T23:59:59Z"
  }'
```

#### Testar Erro de Validação de Data
```bash
# Data de fim anterior à data de início
curl -X POST http://localhost:5002/v1/Contratacoes/Criar \
  -H "Content-Type: application/json" \
  -d '{
    "propostaId": "550e8400-e29b-41d4-a716-446655440001",
    "valorPremio": 5000.00,
    "dataInicioVigencia": "2025-10-01T00:00:00Z",
    "dataFimVigencia": "2025-09-01T23:59:59Z"
  }'
```

## 📝 Licença

Este projeto foi desenvolvido como parte do teste técnico INDT.

---