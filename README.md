<div align="center">

# API Versioning

*Uma minimal API em ASP.NET Core que demonstra versionamento de contratos com [`Asp.Versioning`](https://github.com/dotnet/aspnet-api-versioning) e documentação interativa com [Scalar](https://scalar.com).*

[![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com)
[![Licença](https://img.shields.io/badge/Licen%C3%A7a-MIT-blue?style=flat-square)](LICENSE)

[Visão geral](#visão-geral) • [Por que versionar APIs?](#por-que-versionar-apis) • [Versões da API](#versões-da-api) • [Como começar](#como-começar) • [Estrutura do projeto](#estrutura-do-projeto)

</div>

## Visão geral

Este repositório demonstra como versionar uma minimal API com ASP.NET Core. A API de exemplo fornece previsões do tempo e mostra como evoluir o contrato em três versões, mantendo rotas e documentos OpenAPI organizados por versão.

> [!NOTE]
> O projeto utiliza versionamento por segmento de URL (`/api/v{version}/...`). No ambiente de desenvolvimento, os documentos de cada versão são disponibilizados na interface do [Scalar](https://scalar.com).

## Por que versionar APIs?

À medida que um software cresce, suas APIs passam a atender mais consumidores, integrações e casos de uso. Nesse cenário, uma alteração aparentemente pequena — como renomear um campo, mudar seu formato ou tornar um parâmetro obrigatório — pode interromper aplicações que dependem do contrato atual.

O versionamento permite evoluir a API sem obrigar todos os consumidores a migrarem ao mesmo tempo. Com versões explícitas, é possível:

- **Preservar a compatibilidade:** manter contratos existentes funcionando enquanto novas capacidades são introduzidas.
- **Evoluir com segurança:** agrupar mudanças incompatíveis em uma nova versão, sem surpreender os clientes atuais.
- **Planejar migrações:** comunicar a descontinuação de uma versão e oferecer tempo para que os consumidores adotem a seguinte.
- **Reduzir acoplamento entre equipes:** permitir que provedores e consumidores atualizem suas aplicações em ritmos diferentes.

Versionamento não substitui uma boa gestão de contratos: mudanças compatíveis devem continuar sendo preferidas. Ele oferece um caminho explícito e previsível quando mudanças incompatíveis se tornam necessárias.

## Versões da API

Os endpoints são agrupados sob `/api/v{version:apiVersion}/forecasts` e compartilham o modelo `WeatherForecast`, que expõe propriedades adicionais conforme a versão.

| Versão | Rota                               | Destaques                                                                                 |
| ------ | ---------------------------------- | ----------------------------------------------------------------------------------------- |
| `v1`   | `GET /api/v1/forecasts`            | Retorna a previsão para 5 dias. Está marcada como **obsoleta**.                           |
| `v2`   | `GET /api/v2/forecasts/{location}` | Adiciona o parâmetro obrigatório `location` e a propriedade `Location` na resposta.       |
| `v3`   | `GET /api/v3/forecasts/{location}` | Adiciona as propriedades `TemperatureF` e `TemperatureK`, calculadas a partir de Celsius. |

As propriedades específicas de versão são marcadas com `[VisibleInApiVersion]` no registro compartilhado [`WeatherForecast`](Src/CodeLab.APIVersioned.API/Models/WeatherForecast.cs). Assim, o contrato exposto pode variar entre versões sem manter modelos de resposta separados.

## Como começar

### Pré-requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download) ou posterior.

### Executar a API

```bash
cd Src/CodeLab.APIVersioned.API
dotnet run
```

No perfil de desenvolvimento, a API inicia em `https://localhost:7000` e disponibiliza a referência do Scalar na URL raiz. A interface permite selecionar e consultar o documento OpenAPI de cada versão.

### Testar os endpoints

Você também pode chamar os endpoints diretamente:

```bash
curl https://localhost:7000/api/v1/forecasts
curl https://localhost:7000/api/v2/forecasts/Paris
curl https://localhost:7000/api/v3/forecasts/Paris
```

> [!TIP]
> Os documentos OpenAPI por versão são gerados no diretório [`Docs/`](Src/CodeLab.APIVersioned.API/Docs), permitindo comparar os contratos sem executar a API.

## Estrutura do projeto

```text
Src/CodeLab.APIVersioned.API/
├── Endpoints/
│   ├── EndpointBuilder.cs      # Configura os grupos de rotas versionados
│   ├── V1/Endpoint.cs          # Endpoint v1 (obsoleto)
│   ├── V2/Endpoint.cs          # Endpoint v2 (inclui localização)
│   └── V3/Endpoint.cs          # Endpoint v3 (inclui temperaturas F/K)
├── Infrastructure/
│   └── APIVersioning/
│       └── APIVersions.cs      # Declara as versões suportadas
├── Models/
│   └── WeatherForecast.cs      # Modelo compartilhado com propriedades versionadas
├── Helpers/
│   └── WeatherForecastSummary.cs
└── Program.cs                  # Configuração da aplicação, OpenAPI e Scalar
```

## Tecnologias

- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis)
- [Asp.Versioning](https://github.com/dotnet/aspnet-api-versioning) — versionamento da API e documentos OpenAPI por versão.
- [Scalar.AspNetCore](https://github.com/scalar/scalar) — interface interativa para explorar a API.
