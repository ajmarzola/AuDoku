# ADR-001 — C# e .NET como plataforma tecnológica

Data da decisão: 30/12/2026. Estado: aprovada.

## Contexto

O AuDoku é um puzzle 2D para Android, de desenvolvimento individual. A experiência existente em C# e .NET favorece produtividade e manutenção.

## Decisão

Utilizar C#, .NET 11 estável, Visual Studio 2026 e Git. Android é o destino principal; Windows é apoio ao desenvolvimento, sem compromisso de distribuição comercial. O SDK é selecionado pelo `global.json`, sem previews.

O jogo será single-player e offline, com persistência local, sem backend próprio ou infraestrutura cloud.

## Consequências

Aproveitamento da experiência existente e possibilidade de testes independentes da plataforma. Atualizações do SDK e workloads devem respeitar compatibilidade e suporte. A tecnologia gráfica é tratada no [ADR-003](003-apresentacao-maui.md).
