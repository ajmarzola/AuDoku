# AuDoku

Jogo casual de lógica para Android, desenvolvido em C#, com temática de cachorros e geração procedural de desafios. O funcionamento previsto é single-player e offline, sem backend ou infraestrutura cloud.

Esta entrega estabelece apenas a estrutura inicial. Ainda não há tabuleiro, modelos de domínio, regras, geração, solver, persistência ou funcionalidades de jogo.

## Stack aprovada

- .NET 11 e C# 15 estável (versão padrão do SDK, sem habilitar preview).
- Visual Studio 2026.
- .NET MAUI 11 para Android (principal) e Windows (apoio ao desenvolvimento).
- Microsoft.Maui.Graphics para renderização futura, sem dependência direta adicional nesta etapa.
- xUnit.net v3, VSTest e Git.
- JSON e System.Text.Json para persistência futura.
- Arquitetura modular; MVVM será aplicado quando houver necessidade concreta.

A adoção do MAUI é condicional à avaliação inicial da qualidade visual, interatividade e performance. MonoGame é a alternativa aprovada para eventual substituição da apresentação, preservando Core, Tests e Tools. Não há integração com MonoGame nesta etapa.

## Pré-requisitos

- Windows com Visual Studio 2026 e workload **Desenvolvimento de interface do usuário de aplicativo multiplataforma .NET**, incluindo Android e Windows.
- SDK .NET **11.0.101** ou patch estável compatível da faixa 11.0.1xx. O `global.json` usa `latestPatch` na mesma feature band e impede seleção de SDK preview.
- Workloads `android` e `maui-windows` para .NET 11, incluindo os packs MAUI para Android e Windows.
- Android SDK com plataforma API 37 e build-tools 37.0.0, e Microsoft OpenJDK 21 compatível com o workload instalado.
- Windows SDK 10.0.19041.0 ou compatível com o TFM configurado e componentes WinUI/Windows App SDK fornecidos pela infraestrutura MAUI.
- Acesso ao NuGet para a primeira restauração. Isso não implica acesso de rede pelo jogo.

Diagnóstico:

```powershell
dotnet --info
dotnet workload list
dotnet new list
```

Se faltarem componentes, regularize-os pelo Visual Studio Installer, selecionando os componentes padrão do workload MAUI e os SDKs Android/Windows correspondentes. Não use previews nem troque o target para uma versão anterior como contorno. Nenhuma instalação global é executada pelos projetos.

## Estrutura e responsabilidades

```text
AuDoku.sln
src/
  AuDoku.Core/       # Motor lógico independente de UI e plataforma; vazio nesta etapa
  AuDoku.App/        # Aplicativo MAUI, tela provisória com apenas AuDoku
    Platforms/
      Android/
      Windows/
    Resources/
      AppIcon/
      Splash/
tests/
  AuDoku.Tests/      # Um único smoke test da infraestrutura
tools/
  AuDoku.Tools/      # Console mínimo para futuras ferramentas de desenvolvimento
docs/
  gdd/              # Reservado; apenas .gitkeep
  architecture/     # Arquitetura vigente
  adr/              # Registro de decisões arquiteturais
```

A solução usa o formato tradicional `.sln`, com Solution Folders `src`, `tests` e `tools`.

| Projeto | Target Framework | Responsabilidade futura |
| --- | --- | --- |
| AuDoku.Core | `net11.0` | Tabuleiro, regiões, regras, geração, solver, dedução, unicidade, dificuldade, estado e progresso |
| AuDoku.App | `net11.0-android`; `net11.0-windows10.0.19041.0` | Apresentação, toque, animações, áudio, háptica, navegação, persistência e integração com plataforma |
| AuDoku.Tests | `net11.0` | Testes do Core executáveis sem MAUI ou Android |
| AuDoku.Tools | `net11.0` | Experimentação, geração, estatística, balanceamento, performance, seeds e exportação |

Referências permitidas:

```text
AuDoku.App   -> AuDoku.Core
AuDoku.Tests -> AuDoku.Core
AuDoku.Tools -> AuDoku.Core
```

O Core não referencia projetos, pacotes NuGet ou APIs de plataforma. Nullable Reference Types e Implicit Usings estão habilitados nos quatro projetos. Os namespaces raiz correspondem aos nomes dos projetos.

## Compilação

Execute na raiz do repositório:

```powershell
dotnet sln AuDoku.sln list
dotnet restore AuDoku.sln
dotnet build AuDoku.sln --configuration Debug
```

Compilação individual, útil para separar o motor lógico dos requisitos da apresentação:

```powershell
dotnet build src/AuDoku.Core/AuDoku.Core.csproj --configuration Debug
dotnet build tools/AuDoku.Tools/AuDoku.Tools.csproj --configuration Debug
dotnet build tests/AuDoku.Tests/AuDoku.Tests.csproj --configuration Debug
dotnet build src/AuDoku.App/AuDoku.App.csproj --configuration Debug --framework net11.0-android
dotnet build src/AuDoku.App/AuDoku.App.csproj --configuration Debug --framework net11.0-windows10.0.19041.0
```

O Android exige no mínimo API 24. O target Windows compila contra SDK 10.0.19041.0 e declara Windows 10 1809 (10.0.17763.0) como mínimo. O aplicativo Windows é inicialmente não empacotado (`WindowsPackageType=None`).

## Execução e testes

```powershell
dotnet run --project tools/AuDoku.Tools/AuDoku.Tools.csproj
dotnet test tests/AuDoku.Tests/AuDoku.Tests.csproj
```

O console imprime `AuDoku.Tools`. O único teste, `InfrastructureSmokeTests.CoreAssembly_CanBeLoaded`, categoria `Infrastructure`, verifica o carregamento do assembly Core. Não representa teste de regras do jogo. O adaptador `xunit.runner.visualstudio` permite descoberta no Test Explorer do Visual Studio; a CLI usa VSTest.

Para trabalhar apenas com Core, Tools e Tests, não é necessário restaurar nem compilar a solução inteira: execute diretamente os comandos desses projetos. Seus grafos de dependência não incluem MAUI ou Android.

No Visual Studio, abra `AuDoku.sln`, selecione `AuDoku.App` como projeto de inicialização e escolha um dispositivo/emulador Android ou Windows Machine. Para executar Windows pela CLI:

```powershell
dotnet run --project src/AuDoku.App/AuDoku.App.csproj --framework net11.0-windows10.0.19041.0
```

O identificador **`com.example.audoku` é provisório**, assim como os recursos neutros de ícone/splash. Devem ser definidos antes da publicação. A tela atual não representa a identidade visual definitiva. Não foram implementados menus nem navegação funcional.

## Dependências diretas

| Projeto | Pacote | Versão |
| --- | --- | --- |
| App | Microsoft.Maui.Controls | 11.0.0 |
| Tests | Microsoft.NET.Test.Sdk | 18.6.0 |
| Tests | xunit.v3.mtp-off | 3.2.2 |
| Tests | xunit.runner.visualstudio | 3.1.5 |

Core e Tools não possuem pacotes diretos. As versões dos pacotes são estáveis e explícitas; os packs de plataforma são fornecidos pelos workloads instalados.

## Git e documentação

O `.gitignore` cobre artefatos .NET/MAUI/Visual Studio, pacotes Android gerados, arquivos locais de usuário e chaves privadas de assinatura. Não versionar certificados privados, keystores ou segredos.

- [Arquitetura vigente](docs/architecture/README.md).
- [Decisões arquiteturais (ADRs)](docs/adr/README.md).
- [Relatório da entrega 001](docs/001-estrutura-inicial.md): histórico da implementação e das validações locais reportadas pelo Codex.

O GDD permanece reservado para documentação funcional. A orientação retrato e a integração com Google Play Games ainda não foram implementadas. A execução interativa do App e a descoberta de testes no Test Explorer não foram verificadas manualmente. Os resultados de build e testes documentados referem-se à execução local reportada na entrega 001; não equivalem à validação da PoC.

Referências oficiais: [.NET 11](https://dotnet.microsoft.com/en-us/download/dotnet/11.0), [instalação do MAUI](https://learn.microsoft.com/en-us/dotnet/maui/get-started/installation?view=net-maui-11.0) e [plataformas suportadas](https://learn.microsoft.com/en-us/dotnet/maui/supported-platforms).
