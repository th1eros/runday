# VEOPACE

Aplicativo de controle e planejamento de treinos de corrida desenvolvido em C# com arquitetura limpa (Domain-Driven Design).

## Arquitetura
- **VEOPACE.Domain**: Entidades e regras de negócio.
- **VEOPACE.Application**: DTOs, interfaces e serviços de aplicação.
- **VEOPACE.Infrastructure**: Persistência (SQLite/EF Core) e repositórios.
- **VEOPACE.Api**: Controladores REST, endpoints e documentação Swagger.

## Execução

```powershell
dotnet watch --project VEOPACE.Api