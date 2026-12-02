# TesteJoaoSarafim

API para consultar cotações de moedas usando a Frankfurter

Antes de consultar a API externa, o sistema verifica se as cotações já estão salvas no banco. Somente os dados que ainda não existem são buscados e armazenados

## Tecnologias

- .NET 10
- ASP.NET Core
- Entity Framework Core
- SQL Server
- Swagger
- Serilog

## Banco de dados

Execute os scripts da pasta `TesteJoaoSarafim.Database` pelo SQL Server Management Studio nesta ordem:

001_CreateDatabase.sql
002_CreateTables.sql
003_SeedCurrencies.sql

Depois confira a connection string no arquivo `appsettings.json`:

"DefaultConnection": "Server=.\\SQLEXPRESS;Database=TesteJoaoSarafimDb;Trusted_Connection=True;TrustServerCertificate=True"

Se necessário, altere o nome do servidor para a sua instância do SQL Server

## Como executar

1. Abra o arquivo `TesteJoaoSarafim.slnx` no Visual Studio
2. Defina `TesteJoaoSarafim.Api` como projeto de inicialização
3. Execute os scripts do banco
4. Confira a connection string
5. Inicie o projeto

O Swagger estará disponível em:

https://localhost:7019/swagger

## Consulta

Endpoint:

```http
GET /api/exchange-rates
```

Exemplo:

```http
GET /api/exchange-rates?from=USD&to=BRL&startDate=2025-09-01&endDate=2025-09-05
```

Exemplo de resposta:

```json
{
  "from": "USD",
  "to": "BRL",
  "startDate": "2025-09-01",
  "endDate": "2025-09-05",
  "rates": [
    {
      "date": "2025-09-01",
      "rate": 5.42170000
    }
  ]
}
```

As datas devem ser informadas no formato `yyyy-MM-dd`
