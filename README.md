# RunDay

Aplicativo de controle e planejamento de treinos de corrida desenvolvido em C# com arquitetura limpa (Domain-Driven Design).

## Arquitetura
- **Runday.Domain**: Entidades e regras de negócio.
- **Runday.Application**: DTOs, interfaces e serviços de aplicação.
- **Runday.Infrastructure**: Persistência (SQLite/EF Core) e repositórios.
- **Runday.Api**: Controladores REST, endpoints e documentação Swagger.

## Execução

```powershell
dotnet watch --project Runday.Api