# HuperNewsletter

HuperNewsletter é uma aplicação .NET de exemplo que demonstra a geração automática de uma newsletter semanal com Microsoft Agent Framework e Ollama.

A aplicação recupera artigos da semana, envia os dados para agentes locais de IA para gerar o título e o conteúdo da newsletter e percorre uma lista de inscritos para executar o envio.

## Recursos

- Geração de título com agente especializado
- Geração de conteúdo da newsletter
- Prompts carregados como recursos embedded
- Worker em segundo plano executado pela API
- Arquitetura separada em Core, Infra, AI e API
- Injeção de dependência e serviços keyados
- Integração local com Ollama

## Tecnologias

- C#
- ASP.NET Core
- .NET 11 para a API
- .NET 10 para os projetos de domínio, infraestrutura e IA
- Microsoft Agent Framework
- OllamaSharp
- Ollama

## Estrutura da solução

```text
HuperNewsletter/
├── HuperNewsletter.Api/       # Aplicação ASP.NET Core e worker em segundo plano
├── HuperNewsletter.Ai/        # Agentes de IA e provedores de prompts
├── HuperNewsletter.Core/      # Modelos, contratos e configurações compartilhadas
├── HuperNewsletter.Infra/     # Repositórios e serviços de aplicação
└── HuperNewsletter.slnx       # Arquivo da solução
```

## Como funciona

1. O `HuperNewsletterWorker` inicia junto com a API.
2. O `NewsletterService` solicita os artigos recentes ao repositório de artigos.
3. O `TitleGeneratorAgent` gera um título com base nos artigos.
4. O `NewsletterGeneratorAgent` gera o conteúdo da newsletter.
5. O serviço solicita os inscritos ao repositório correspondente.
6. O `EmailService` executa a etapa de envio para cada inscrito.

Os agentes usam o modelo Ollama `gemma4:e4b` disponível em `http://localhost:11434`. Os prompts são definidos em:

- `HuperNewsletter.Ai/Prompts/TitleGeneratorAgent.md`
- `HuperNewsletter.Ai/Prompts/NewsletterGeneratorAgent.md`

## Pré-requisitos

- .NET SDK compatível com os projetos da solução
- Visual Studio 2026 ou IDE compatível
- [Ollama](https://ollama.com/) instalado e em execução
- Modelo configurado no projeto:

```powershell
ollama pull gemma4:e4b
ollama serve
```

## Executando o projeto

1. Restaure os pacotes e abra a solução:

```powershell
dotnet restore HuperNewsletter.slnx
```

2. Execute a API:

```powershell
dotnet run --project HuperNewsletter.Api/HuperNewsletter.Api.csproj
```

3. Acesse uma das URLs configuradas no `launchSettings.json`:

- `http://localhost:5140`
- `https://localhost:7198`

O endpoint raiz responde com `Hello World!`.

## Comportamento atual

Este projeto é um protótipo educacional e contém implementações simuladas:

- `ArticleRepository` retorna uma coleção fixa de artigos.
- `SubscriberRepository` retorna uma coleção fixa de inscritos.
- `EmailService` registra o envio, mas não utiliza um provedor SMTP real.
- O worker executa o processamento a cada cinco segundos enquanto a aplicação está ativa.
- O cálculo para o próximo domingo às 08:00 está implementado, mas não é usado pelo ciclo atual enquanto o intervalo estiver fixado em cinco segundos.
- `AzureStoragePromptProvider` está definido como ponto de extensão e ainda não foi implementado.

Altere essas implementações antes de usar o projeto em produção.

## Pontos de extensão

- Substitua `ArticleRepository` por uma integração com banco de dados, RSS ou API de conteúdo.
- Substitua `SubscriberRepository` por uma fonte persistente de inscritos.
- Implemente `IEmailService` com um provedor real de e-mail.
- Troque o provider de prompts por armazenamento externo, como Azure Storage.
- Ajuste o intervalo e o agendamento do `HuperNewsletterWorker`.
- Configure o modelo Ollama e o endereço da API por meio de configuração da aplicação.

## Compilando a solução

```powershell
dotnet build HuperNewsletter.slnx
```
