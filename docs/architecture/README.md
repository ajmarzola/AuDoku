# Arquitetura do AuDoku

Status: aprovada em 30/12/2026, com adoção condicional do MAUI.

## Estrutura da solução

A solução tradicional `AuDoku.sln` contém quatro projetos, agrupados em Solution Folders `src`, `tests` e `tools`.

| Projeto | Caminho | Responsabilidades previstas |
| --- | --- | --- |
| AuDoku.Core | src/AuDoku.Core | Tabuleiro, regiões, regras, geração, solver, dedução, unicidade, dificuldade, estado e modelo de progresso |
| AuDoku.App | src/AuDoku.App | Apresentação, renderização, toque, animações, áudio, háptica, navegação, persistência concreta e integração de plataforma |
| AuDoku.Tests | tests/AuDoku.Tests | Testes automatizados do Core |
| AuDoku.Tools | tools/AuDoku.Tools | Experimentação, geração, estatísticas, seeds, performance e balanceamento; não distribuído com o jogo |

```text
AuDoku.App   -> AuDoku.Core
AuDoku.Tests -> AuDoku.Core
AuDoku.Tools -> AuDoku.Core
```

Core é uma biblioteca .NET pura, sem referências aos demais projetos nem dependências de plataforma ou bibliotecas gráficas. Tests e Tools não dependem de MAUI. Não introduzir ciclos, projetos adicionais ou abstrações sem necessidade concreta.

## Stack aprovada

C# / .NET 11 estável / Visual Studio 2026 / Git. Android é o destino; Windows é auxiliar. MAUI 11 e Microsoft.Maui.Graphics são escolhas condicionais, com MonoGame como alternativa. MVVM quando aplicável. Persistência planejada em JSON e System.Text.Json; MAUI Preferences para preferências enquanto MAUI for utilizado. Microsoft.Extensions.DependencyInjection quando necessário. xUnit para testes. BenchmarkDotNet somente quando justificado. Distribuição futura via Google Play em AAB.

Sem banco de dados, backend próprio, infraestrutura cloud ou monetização no escopo inicial. A partida deve funcionar offline; integrações de plataforma não devem tornar a partida dependente de rede.

## Validação antecipada da apresentação

A tela provisória da entrega 001 não constitui a PoC. Antes de investir substancialmente na interface, avaliar a capacidade do MAUI de oferecer identidade visual de jogo casual, sem aspecto de CRUD.

Escopo recomendado da PoC, a detalhar na atividade correspondente: tela inicial, tabuleiro estático com regiões irregulares, sprites, toque, animações, áudio, háptica, adaptação a telas em retrato e acessibilidade. Validar em Android físico e avaliar geração de AAB em Release. Se houver limitações relevantes ou esforço desproporcional, migrar cedo para MonoGame, preservando Core, Tests e Tools.

## Situação atual

Entrega 001 contém apenas estrutura, tela provisória, console mínimo e smoke test. Não há lógica de jogo nem persistência implementadas. Orientação retrato e integração com Google Play Games ainda não implementadas. Execução interativa, Test Explorer e PoC pendentes de validação.

- [ADRs](../adr/README.md)
- [Relatório histórico da entrega 001](../001-estrutura-inicial.md)
- [README e comandos](../../README.md)

O GDD permanece reservado para documentação funcional.
