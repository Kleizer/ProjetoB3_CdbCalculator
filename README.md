# CDB Calculator — Projeto de Avaliação B3

Solução para o desafio técnico da Diretoria de Desenvolvimento de Sistemas de Middle e Back Office da B3, com o objetivo de calcular o rendimento bruto e líquido de um investimento em CDB.

---

## Estrutura da Solução

```
CdbCalculatorSolution/
├── Backend/
│    ├── Src/
│    │    ├── CdbCalculator.Api/              # Camada de apresentação (Web API)
│    │    ├── CdbCalculator.Application/      # Camada de aplicação (DTOs, serviços, validação)
│    │    ├── CdbCalculator.Domain/           # Camada de domínio (regras de negócio, interfaces)
│    │    └── CdbCalculator.Infrastructure/   # Camada de infraestrutura (extensão futura)
│    └── Tests/
│         └── CdbCalculator.Tests/           # Testes unitários
├── Frontend/
│    └── CdbCalculator.Ui/                   # Front-end Angular
├── coverage.runsettings                     # Configuração de cobertura de código
├── run-tests.bat                            # Script para executar testes e gerar relatório
└── CdbCalculatorSolution.sln
```

---

## Decisões Técnicas

### Framework
O enunciado menciona .NET Framework 4.7.2 ou superior. Foi utilizado **.NET 9 (ASP.NET Core)**, que atende ao requisito de versão superior e representa a plataforma atual e com suporte ativo da Microsoft, trazendo melhorias significativas de performance, segurança e produtividade.

### Arquitetura em Camadas
A solução segue uma arquitetura em camadas com separação clara de responsabilidades:

- **Api** — Controllers, middlewares e configuração da aplicação
- **Application** — Orquestração dos casos de uso, DTOs e validação de entrada via FluentValidation
- **Domain** — Regras de negócio puras, sem dependência de frameworks externos
- **Infrastructure** — Camada preparada para evoluções futuras (ver seção abaixo)

### Padrões Utilizados
- **SOLID** — Cada classe tem responsabilidade única; dependências são injetadas por interfaces
- **Strategy Pattern** — As faixas de imposto são implementadas como estratégias independentes (`UpToSixMonthsTaxStrategy`, `UpToTwelveMonthsTaxStrategy`, etc.), permitindo adicionar novas faixas sem alterar o código existente
- **Dependency Injection** — Toda a composição de objetos é feita via DI nativa do ASP.NET Core
- **Middleware de Exceção** — Tratamento centralizado de erros via `ExceptionMiddleware`
- **FluentValidation** — Validação de entrada desacoplada da camada de domínio

### Análise de Código
- `SonarAnalyzer.CSharp` configurado como analisador em todos os projetos
- `TreatWarningsAsErrors=true` ativo, garantindo que nenhum alerta de análise seja ignorado
- `EnableNETAnalyzers=true` com `AnalysisLevel=latest`

---

## Cálculo do CDB

A fórmula utilizada é aplicada de forma composta mês a mês:

```
VF = VI × [1 + (CDI × TB)]
```

Onde:
- **VF** = Valor final do mês
- **VI** = Valor inicial (ou valor acumulado do mês anterior)
- **CDI** = 0,9% (fixo para o exercício)
- **TB** = 108% (fixo para o exercício)

### Tabela de Imposto de Renda

O imposto incide sobre o **rendimento** (VF − VI original):

| Prazo         | Alíquota |
|---------------|----------|
| Até 6 meses   | 22,5%    |
| Até 12 meses  | 20,0%    |
| Até 24 meses  | 17,5%    |
| Acima de 24   | 15,0%    |

---

## Projeto Infrastructure (Extensão Futura)

O projeto `CdbCalculator.Infrastructure` foi incluído na solução de forma intencional, sem implementação atual. Ele representa um ponto de extensão planejado para evoluções como:

- Busca da taxa CDI em tempo real via API do Banco Central
- Busca da taxa TB (taxa do banco) a partir de um banco de dados
- Integração com fontes externas de cotações

Com essa estrutura já presente, a adição dessas funcionalidades não exigiria alterações na camada de domínio — apenas a implementação das interfaces já definidas.

---

## Pré-requisitos

### Back-end (Web API)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)
- [ReportGenerator](https://github.com/danielpalme/ReportGenerator) (para relatório de cobertura):
  ```bash
  dotnet tool install -g dotnet-reportgenerator-globaltool
  ```

### Front-end (Angular)
- [Node.js](https://nodejs.org/pt-br/download)
- Angular CLI:
  ```bash
  npm install -g @angular/cli
  ```

---

## Como Executar

### Web API

```bash
cd CdbCalculator.Api
dotnet run
```

A API estará disponível em:
- HTTP: `http://localhost:5010`
- HTTPS: `https://localhost:7121`
- Swagger: `https://localhost:7121/swagger`

### Front-end Angular

```bash
cd CdbCalculator.Ui
npm install
ng serve -o
```

> A URL da API é configurada em `src/environments/environment.ts`. Por padrão aponta para `https://localhost:7121`. Altere esse arquivo caso a API esteja em outro endereço. Certifique-se de que a API está rodando antes de usar a interface.

---

## Testes e Cobertura de Código

### Opção 1 — Script automático (recomendado)

Na raiz da solução, execute o arquivo `run-tests.bat` com um duplo clique. O script irá:
1. Executar todos os testes com coleta de cobertura
2. Gerar o relatório HTML
3. Abrir o relatório automaticamente no navegador

### Opção 2 — Manual via terminal

```bash
# 1. Executar os testes
dotnet test --collect:"XPlat Code Coverage" --settings coverage.runsettings

# 2. Gerar o relatório
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# 3. Abrir o relatório
start coverage-report/index.html
```

A cobertura atual da camada lógica é de **100%** de linhas e branches.

### Frameworks de Teste
- **xUnit** — Framework de testes
- **Moq** — Mocks e stubs
- **FluentAssertions** — Asserções legíveis
- **Coverlet** — Coleta de cobertura de código

---

## Endpoint da API

### `POST /api/cdb/calculate`

**Request:**
```json
{
  "initialValue": 1000.00,
  "months": 12
}
```

**Response:**
```json
{
  "grossAmount": 1112.68,
  "netAmount": 1090.14
}
```

**Validações:**
- `initialValue` deve ser maior que 0
- `months` deve ser maior que 1
