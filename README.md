&#x20;\<p align="center">
&#x20; \<img src="frontend/veopace-web/public/brand/VPsimbolo.png" alt="Símbolo VEOPACE" width="180" />
\</p>

\<h1 align="center">VEOPACE\</h1>

\<p align="center">   \<strong>Planejamento, acompanhamento e inteligência para seus treinos de corrida.\</strong> \</p>

\<p align="center">   Plataforma web para organizar treinos, acompanhar a execução e analisar a evolução do corredor. \</p>

---

## Visão geral

O VEOPACE é uma plataforma de treinamento de corrida desenvolvida com frontend React e backend .NET. A aplicação reúne planejamento de treinos, acompanhamento de sessões, indicadores de desempenho e informações biométricas em uma experiência integrada.

## Funcionalidades

- **Perfil e biometria:** cadastro e acompanhamento de informações do corredor.
- **Planejamento de treinos:** criação, organização e edição de sessões de corrida.
- **Calendário:** visualização dos treinos planejados e executados.
- **Execução com GPS:** registro de atividades e informações de percurso.
- **Performance:** acompanhamento de métricas, histórico e resultados.
- **Intelligence:** painéis de análise e comparação da evolução do treinamento.
- **Histórico de VO₂:** registro e acompanhamento de avaliações de capacidade aeróbica.

## Tecnologias

| Camada       | Tecnologias                    |
| ------------ | ------------------------------ |
| Frontend     | React 18, TypeScript, Vite     |
| Backend      | C# e .NET 8                    |
| API          | ASP.NET Core                   |
| Persistência | Entity Framework Core e SQLite |
| Testes       | xUnit                          |
| Estilização  | CSS e Tailwind CSS             |
| Automação    | GitHub Actions                 |

## Arquitetura

- **VEOPACE.Domain:** entidades e regras centrais do domínio.
- **VEOPACE.Application:** serviços, interfaces, DTOs e validadores.
- **VEOPACE.Infrastructure:** persistência, Entity Framework Core e repositórios.
- **VEOPACE.Api:** endpoints REST, autenticação, middlewares e configuração da API.
- **VEOPACE.Api.Tests:** testes da camada de API.
- **VEOPACE.Application.Tests:** testes dos serviços e validadores.
- **VEOPACE.Infrastructure.Tests:** testes da persistência.

Frontend em `frontend/veopace-web`.

## Estrutura do repositório

```text
VEOPACE/
├── .github/
│   └── workflows/
├── VEOPACE.Api/
├── VEOPACE.Api.Tests/
├── VEOPACE.Application/
├── VEOPACE.Application.Tests/
├── VEOPACE.Domain/
├── VEOPACE.Infrastructure/
├── VEOPACE.Infrastructure.Tests/
├── frontend/
│   └── veopace-web/
├── tools/
│   └── VEOPACE.DbInspector/
└── VEOPACE.sln
```

## Requisitos para desenvolvimento

- .NET SDK 8
- Node.js 22
- npm
- Git

## Executar localmente

### Backend

Na raiz do repositório:

```powershell
dotnet restore VEOPACE.sln
dotnet build VEOPACE.sln
dotnet test VEOPACE.sln
dotnet run --project VEOPACE.Api
```

### Frontend

Em outro terminal:

```powershell
Set-Location frontend/veopace-web
npm ci
npm run dev
```

A URL da API deve ser configurada conforme o ambiente de execução do frontend.

## Integração contínua

O repositório contém um workflow em `.github/workflows/ci.yml` para automatizar a validação do backend e a compilação do frontend.

A implantação contínua na Oracle Cloud Infrastructure (OCI) será documentada quando a configuração de deploy estiver concluída.

## Segurança

- Não versionar senhas, tokens, chaves privadas ou credenciais.
- Manter segredos de automação nos GitHub Actions Secrets.
- Proteger os dados persistentes e os arquivos de banco de dados.
- Validar autenticação e autorização nos endpoints da API.

## Repositório

[github.com/th1eros/veopace](https://github.com/th1eros/veopace)