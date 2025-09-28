# Sistema de Gestão de Propostas e Contratação de Seguros

Este projeto implementa uma plataforma de seguros baseada em microserviços utilizando Arquitetura Hexagonal (Ports & Adapters), desenvolvida como parte do desafio técnico INDT.

## 🏗️ Arquitetura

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
- **xUnit + FluentAssertions + Moq** - Framework de testes
- **Arquitetura Hexagonal** - Padrão arquitetural
- **Clean Architecture** - Organização em camadas
- **DDD (Domain-Driven Design)** - Modelagem de domínio
- **SOLID Principles** - Princípios de desenvolvimento

## 📁 Estrutura do Projeto

```
DesafioINDT/
├── docker-compose.yml                          # Orquestração principal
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
└── CLAUDE.md                                   # Documentação para Claude Code
```

## 🐳 Execução com Docker (Recomendado)

### Pré-requisitos
- Docker
- Docker Compose

### Executar todo o sistema
```bash
# Clonar o repositório
git clone <repository-url>
cd DesafioINDT

# Iniciar todos os serviços
docker-compose up -d

# Verificar logs
docker-compose logs -f
```

### Executar serviços individualmente
```bash
# PropostaService
cd PropostaService
docker-compose up -d

# ContratacaoService
cd ContratacaoService
docker-compose up -d
```

### Parar os serviços
```bash
# Parar todos os serviços
docker-compose down

# Parar e remover volumes (dados do banco)
docker-compose down -v
```

## 🌐 Endpoints das APIs

### PropostaService - http://localhost:5001
- **Swagger UI**: http://localhost:5001/swagger
- **GET** `/api/propostas` - Listar propostas
- **POST** `/api/propostas` - Criar nova proposta
- **GET** `/api/propostas/{id}` - Obter proposta por ID
- **PUT** `/api/propostas/{id}/status` - Atualizar status da proposta

### ContratacaoService - http://localhost:5002
- **Swagger UI**: http://localhost:5002/swagger
- **GET** `/api/contratacoes` - Listar contratações
- **POST** `/api/contratacoes` - Contratar proposta aprovada
- **GET** `/api/contratacoes/{id}` - Obter contratação por ID

## 💾 Banco de Dados

### PropostaService Database (Porta 5432)
```
Host: localhost
Database: proposta_db
Username: proposta_user
Password: proposta_pass
```

### ContratacaoService Database (Porta 5433)
```
Host: localhost
Database: contratacao_db
Username: contratacao_user
Password: contratacao_pass
```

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

### Executar Testes
```bash
# Todos os testes
dotnet test PropostaService/tests/Bmg.Proposta.UnitTests/
dotnet test ContratacaoService/tests/Bmg.Contratacao.UnitTests/

# Com coverage
dotnet test --collect:"XPlat Code Coverage"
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

Após iniciar com Docker Compose, você pode verificar:

```bash
# Status dos containers
docker-compose ps

# Logs dos serviços
docker-compose logs proposta-api
docker-compose logs contratacao-api

# Health check das APIs
curl http://localhost:5001/health
curl http://localhost:5002/health
```

## 📝 Licença

Este projeto foi desenvolvido como parte do teste técnico INDT.

## 🤝 Contribuição

Para contribuir com o projeto:

1. Fork o repositório
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

---

**Desenvolvido com ❤️ utilizando .NET 8 e Arquitetura Hexagonal**