# ADR-002 — Isolamento do motor lógico e arquitetura modular

Data da decisão: 30/12/2026. Estado: aprovada.

## Contexto

A geração, resolução, unicidade e classificação de dificuldade devem ser testáveis independentemente da apresentação, que poderá mudar.

## Decisão

Manter quatro projetos em `AuDoku.sln`: Core (Class Library), App (apresentação), Tests (xUnit) e Tools (console de desenvolvimento). App, Tests e Tools referenciam apenas Core entre os projetos da solução. Core não depende dos demais projetos, de Android, Windows ou bibliotecas gráficas.

Regras e modelos lógicos pertencem ao Core; persistência concreta e integração com plataforma pertencem ao App. Tools não será distribuído com o jogo.

## Alternativas e consequências

Evitar tanto o acoplamento à interface quanto a separação prematura em múltiplos projetos Domain, Application e Infrastructure. Extrair bibliotecas somente quando houver necessidade concreta. O isolamento permite substituir a apresentação preservando Core, Tests e Tools. Ver [arquitetura](../architecture/README.md).
