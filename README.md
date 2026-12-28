# Pokedex API

API REST em ASP.NET Core (.NET 10) que consome a [PokéAPI](https://pokeapi.co) e devolve somente os dados relevantes, em DTOs próprios.

## Como rodar

Com o SDK do .NET 10:

```
dotnet run --project src/Pokedex.Api
```

A documentação interativa fica em `/swagger`, no endereço que aparecer no terminal.

Com Docker:

```
docker build -t pokedex-api .
docker run --rm -p 8080:8080 pokedex-api
```

Testes (não acessam a internet):

```
dotnet test
```

## Endpoints

| Método e rota | O que faz |
|---|---|
| `GET /api/pokemon?page=1&pageSize=20` | Lista com paginação (`pageSize` de 1 a 100) |
| `GET /api/pokemon?type=fire` | Filtra por tipo |
| `GET /api/pokemon/{idOuNome}` | Detalhes: tipos, habilidades e estatísticas |
| `GET /api/pokemon/{idOuNome}/stats` | Estatísticas base e total |
| `GET /api/pokemon/{idOuNome}/evolution-chain` | Cadeia evolutiva completa |
| `GET /api/abilities/{idOuNome}` | Habilidade e quem pode tê-la |
| `GET /api/types` | Lista de tipos |
| `GET /api/types/{idOuNome}` | Relações de dano do tipo |
| `GET /health` | A aplicação está no ar |
| `GET /health/ready` | A PokéAPI também está respondendo |

Erros seguem o formato Problem Details: `400` entrada inválida, `404` não encontrado, `502` falha na PokéAPI e `504` demora excessiva.

## Organização

```
src/Pokedex.Api             controllers, tratamento de erros, configuração
src/Pokedex.Application     serviço, contratos (DTOs) e a interface do gateway
src/Pokedex.Infrastructure  cliente HTTP, mapeamento, cache e health check
tests/Pokedex.Tests         testes unitários e de integração
```

## Decisões

- **Sem projeto Domain:** a API só lê e transforma dados; não há regra de domínio que justifique a camada.
- **Uma única interface própria (`IPokeApiGateway`):** separa a aplicação do HTTP e permite testar o serviço isolado.
- **Controllers de tipos e habilidades usam o gateway direto:** um serviço ali só repassaria a chamada.
- **Cache com `HybridCache`:** guarda o resultado já mapeado, evita chamadas repetidas simultâneas e não guarda erros. A duração é `PokeApi:CacheMinutes`. A PokéAPI pede que os clientes usem cache.
- **Resiliência:** `AddStandardResilienceHandler` aplica novas tentativas, limite de tempo e circuit breaker.
- **Filtro por tipo paginado em memória:** a PokéAPI devolve todos os Pokémon de um tipo de uma vez.
- **Validação das chaves de rota:** só letras, números e hífen, para a entrada não alterar a URL externa.
- **Swagger sempre ligado:** escolha para um projeto de demonstração; em produção, restrinja ao ambiente de desenvolvimento.
