# AuDoku — 001 — Relatório da estrutura inicial

Data: 30/12/2026 (America/Sao_Paulo).

> Registro histórico da execução local do Codex, anterior ao commit inicial da solução. Os resultados de compilação e testes abaixo são os reportados naquela execução, não uma nova execução de CI ou validação independente. A estrutura foi posteriormente versionada no commit [c0b18f4](https://github.com/ajmarzola/AuDoku/commit/c0b18f4f9f0ea6ec747f80f04b001f923fe7d4b3). Consulte a [arquitetura vigente](architecture/README.md) e os [ADRs](adr/README.md) para as decisões consolidadas.

## Implementação

Criada a solução tradicional `AuDoku.sln` com quatro projetos agrupados em Solution Folders `src`, `tests` e `tools`. O Core permanece sem classes de domínio e sem referências externas. O console imprime apenas `AuDoku.Tools`. O projeto de testes contém um único smoke test de carregamento do Core.

O App usa MAUI 11, com Android e Windows, sem targets ou arquivos iOS/Mac Catalyst. A janela inicial instancia diretamente `MainPage`, contendo somente um Label com `AuDoku`. Foram removidos Shell, contador, imagens, fontes, estilos e outros recursos demonstrativos. Ícone e splash são recursos geométricos neutros provisórios, necessários à infraestrutura. Não foi criada identidade visual.

Nenhuma funcionalidade de jogo, persistência, integração cloud, CI/CD ou MonoGame foi implementada.

## Árvore final dos arquivos de fonte e configuração

Artefatos locais ignorados (`.git`, `.vs`, `bin` e `obj`) não aparecem nesta árvore.

```text
AuDoku/
├── .gitignore
├── AuDoku.sln
├── global.json
├── README.md
├── docs/
│   ├── 001-estrutura-inicial.md
│   ├── adr/
│   │   └── .gitkeep
│   ├── architecture/
│   │   └── .gitkeep
│   └── gdd/
│       └── .gitkeep
├── src/
│   ├── AuDoku.Core/
│   │   └── AuDoku.Core.csproj
│   └── AuDoku.App/
│       ├── AuDoku.App.csproj
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── MainPage.xaml
│       ├── MainPage.xaml.cs
│       ├── MauiProgram.cs
│       ├── Platforms/
│       │   ├── Android/
│       │   │   ├── AndroidManifest.xml
│       │   │   ├── MainActivity.cs
│       │   │   ├── MainApplication.cs
│       │   │   └── Resources/
│       │   │       └── values/
│       │   │           └── colors.xml
│       │   └── Windows/
│       │       ├── App.xaml
│       │       ├── App.xaml.cs
│       │       ├── Package.appxmanifest
│       │       └── app.manifest
│       ├── Properties/
│       │   └── launchSettings.json
│       └── Resources/
│           ├── AppIcon/
│           │   └── appicon.svg
│           └── Splash/
│               └── splash.svg
├── tests/
│   └── AuDoku.Tests/
│       ├── AuDoku.Tests.csproj
│       ├── InfrastructureSmokeTests.cs
│       └── xunit.runner.json
└── tools/
    └── AuDoku.Tools/
        ├── AuDoku.Tools.csproj
        └── Program.cs
```

## Projetos e referências

| Projeto / namespace raiz | Target Framework | Referências de projeto |
| --- | --- | --- |
| AuDoku.Core | net11.0 | Nenhuma |
| AuDoku.App | net11.0-android; net11.0-windows10.0.19041.0 | AuDoku.Core |
| AuDoku.Tests | net11.0 | AuDoku.Core |
| AuDoku.Tools | net11.0 | AuDoku.Core |

A inspeção por MSBuild confirmou `ProjectReference=[]` e `PackageReference=[]` no Core, além de C# `15.0`. Os quatro projetos habilitam Nullable e Implicit Usings. O grafo não contém ciclos ou dependências de UI/plataforma no Core.

## Ambiente e versões utilizadas

| Componente | Versão / situação verificada |
| --- | --- |
| SDK .NET | 11.0.101, estável |
| Runtime .NET | 11.0.1 |
| MSBuild | 18.12.4 |
| Visual Studio Community 2026 | 18.13.2 / 18.13.12514.329; isPrerelease=false |
| C# | 15.0, padrão do SDK |
| Workload maui-windows | Manifest 11.0.0 / faixa 11.0.100 |
| Workload android | Manifest 37.2.31 / faixa 11.0.100 |
| Android SDK | Plataformas android-36 e android-37.0 instaladas; target efetivo 37.0 |
| Android build-tools | 37.0.0 |
| JDK | Microsoft OpenJDK 21.0.8+9-LTS |
| Windows SDKs instalados | 10.0.19041.0, 10.0.26100.0 e 10.0.28000.0 |
| Microsoft.Maui.Controls | 11.0.0 |
| Microsoft.NET.Test.Sdk | 18.6.0 |
| xunit.v3.mtp-off | 3.2.2 |
| xunit.runner.visualstudio | 3.1.5 |
| Microsoft.NET.ILLink.Tasks | 11.0.1, referência automática do SDK no Android |

Também estão instalados workloads ios, maccatalyst, wasm-tools, wasm-tools-net8, wasm-tools-net9 e wasm-tools-net10. Foram preservados; não são dependências dos projetos criados. Nenhum workload ou SDK foi instalado ou modificado.

Os templates `sln`, `classlib`, `maui`, `xunit`, `console` e `gitignore` estavam disponíveis. O Android SDK foi localizado em `C:\Program Files (x86)\Android\android-sdk` e o JDK em `C:\Program Files (x86)\Android\openjdk\jdk-21.0.8`, sem acrescentar caminhos específicos da máquina aos projetos.

## Comandos executados

Inspeção: listagem dos arquivos existentes, procura de `AGENTS.md` (nenhum encontrado nos caminhos aplicáveis), `git status --short`, `git log -1 --oneline`, `dotnet --info`, `dotnet workload list`, `dotnet new list`, ajuda dos templates, `vswhere -latest -format json`, `java -version`, inspeção dos SDKs e configurações NuGet existentes. O repositório já estava inicializado, com um README sem conteúdo e `.vs` local.

Criação:

```powershell
dotnet new sln --name AuDoku --format sln
dotnet new classlib -n AuDoku.Core -o src/AuDoku.Core -f net11.0 --no-restore
dotnet new maui -n AuDoku.App -o src/AuDoku.App -f net11.0 --applicationId com.example.audoku --no-restore
dotnet new xunit -n AuDoku.Tests -o tests/AuDoku.Tests -f net11.0 --xunit-version v3 --test-runner VSTest --no-restore
dotnet new console -n AuDoku.Tools -o tools/AuDoku.Tools -f net11.0 --no-restore
dotnet new gitignore
dotnet add tests/AuDoku.Tests/AuDoku.Tests.csproj reference src/AuDoku.Core/AuDoku.Core.csproj
dotnet add tools/AuDoku.Tools/AuDoku.Tools.csproj reference src/AuDoku.Core/AuDoku.Core.csproj
```

A referência do App foi definida diretamente no `.csproj`. Os arquivos gerados foram reduzidos ao escopo solicitado.

A adição inicial dos projetos por `dotnet sln add --solution-folder` revelou que o SDK habilita `--include-references` por padrão e tentou adicionar o Core novamente em outros agrupamentos. A solução foi inspecionada e corrigida: o App foi adicionado individualmente e o Core removido/reinserido com `--solution-folder src --include-references false`. A verificação final confirmou quatro projetos e os agrupamentos corretos.

```powershell
dotnet sln AuDoku.sln list
dotnet restore src/AuDoku.App/AuDoku.App.csproj
dotnet restore AuDoku.sln
dotnet build src/AuDoku.Core/AuDoku.Core.csproj --configuration Debug --no-restore
dotnet build tools/AuDoku.Tools/AuDoku.Tools.csproj --configuration Debug --no-restore
dotnet run --project tools/AuDoku.Tools/AuDoku.Tools.csproj --no-build
dotnet build tests/AuDoku.Tests/AuDoku.Tests.csproj --configuration Debug --no-restore
dotnet test tests/AuDoku.Tests/AuDoku.Tests.csproj --no-build --no-restore
dotnet test tests/AuDoku.Tests/AuDoku.Tests.csproj --no-build --no-restore --list-tests
dotnet build src/AuDoku.App/AuDoku.App.csproj --configuration Debug --framework net11.0-android --no-restore
dotnet build src/AuDoku.App/AuDoku.App.csproj --configuration Debug --framework net11.0-windows10.0.19041.0 --no-restore
dotnet build AuDoku.sln --configuration Debug --no-restore
```

Verificações adicionais: `dotnet list <projeto> reference` nos quatro projetos; `dotnet list <projeto> package` em App e Tests; consultas `dotnet msbuild -getProperty` / `-getItem`; busca por componentes demonstrativos e targets removidos; `git diff --check`; `git status --short --untracked-files=all`; `git check-ignore` para `.vs`, bin, obj e exemplos de chaves privadas.

## Resultados de validação

| Validação | Resultado |
| --- | --- |
| Restore da solução completa | Sucesso; dependências dos quatro projetos disponíveis |
| Core Debug | Sucesso; 0 warnings, 0 erros |
| Tools Debug | Sucesso; 0 warnings, 0 erros |
| Execução Tools | Sucesso; saída AuDoku.Tools; código 0 |
| Tests Debug | Sucesso; 0 warnings, 0 erros |
| Descoberta CLI/VSTest | Um teste: AuDoku.Tests.InfrastructureSmokeTests.CoreAssembly_CanBeLoaded |
| Execução de testes | 1 aprovado, 0 falhas, 0 ignorados |
| App Android Debug | Sucesso; 0 warnings, 0 erros |
| App Windows Debug | Sucesso; 0 warnings, 0 erros |
| Solução completa Debug | Sucesso; 0 warnings, 0 erros |
| Isolamento do Core | Confirmado por inspeção do projeto/MSBuild e compilação individual |
| Git | Artefatos e chaves ignorados; fontes/documentação disponíveis para revisão |

Não foram ocultados erros ou desabilitadas validações para obter as compilações.

## Warnings, decisões e limitações

- Não houve warnings ou erros nas compilações finais nem falhas nos testes.
- O Git emitiu aviso informativo de normalização LF para CRLF no README, conforme a configuração existente. Nenhuma configuração global foi alterada. `git diff --check` não apontou erro de whitespace.
- `global.json` seleciona SDK estável 11.0.101 com roll-forward apenas de patch da mesma faixa e impede previews.
- xUnit v3 foi escolhido a partir do template instalado, com VSTest para interoperabilidade CLI/Test Explorer. Não foi adicionada biblioteca de cobertura desnecessária.
- A infraestrutura de MVVM não foi introduzida, pois ainda não existem interações ou estado de apresentação que a justifiquem.
- O identificador `com.example.audoku`, a versão 1.0 e os recursos neutros de ícone/splash são provisórios. O Windows permanece não empacotado, como no template.
- A tela mínima foi validada pelo código e pela compilação XAML para ambos os targets. Não foi iniciada uma sessão interativa do App, nem realizado teste em dispositivo/emulador. Avaliações visuais, de interatividade e performance pertencem às próximas etapas autorizadas.
- A descoberta e execução no Test Explorer do Visual Studio não foram verificadas manualmente; o adaptador está configurado e a descoberta/execução via VSTest CLI passou.
- Não há pré-requisito ausente bloqueando esta entrega. Nenhuma instalação global ou alteração das configurações do ambiente foi necessária.

## Critérios de aceite individuais

| # | Critério | Resultado |
| --- | --- | --- |
| 1 | AuDoku.sln criada | Atendido |
| 2 | Quatro projetos criados | Atendido |
| 3 | Estrutura corresponde à arquitetura aprovada | Atendido |
| 4 | Projetos organizados em Solution Folders | Atendido: src, tests e tools |
| 5 | Todos os projetos utilizam .NET 11 | Atendido |
| 6 | App utiliza .NET MAUI 11 | Atendido: Microsoft.Maui.Controls 11.0.0 |
| 7 | Android e Windows configurados como targets | Atendido |
| 8 | Referências entre projetos corretas | Atendido |
| 9 | Core sem dependências de plataforma | Atendido |
| 10 | Ausência de dependências circulares | Atendido |
| 11 | Core compila independentemente do MAUI | Atendido |
| 12 | Console compila e executa | Atendido |
| 13 | Testes descobertos e executados com sucesso | Atendido na CLI/VSTest: 1 aprovado; Test Explorer não inspecionado manualmente |
| 14 | MAUI compila para Android | Atendido |
| 15 | MAUI compila para Windows | Atendido |
| 16 | README criado/atualizado | Atendido |
| 17 | .gitignore adequado | Atendido |
| 18 | Diretórios de documentação criados | Atendido, com .gitkeep |
| 19 | Nenhuma funcionalidade fora do escopo | Atendido |

## Estado do Git ao término da execução local e encerramento

Repositório Git existente preservado. O README foi modificado; solução, projetos, `.gitignore`, `global.json` e documentação são arquivos novos ainda não adicionados ao índice. `.vs`, bin, obj e arquivos de assinatura não aparecem entre os arquivos a versionar. Não foram criados commits, configurados remotos ou realizados pushes.

Entrega encerrada na estrutura inicial. Próximas implementações aguardam revisão e aprovação do usuário.
