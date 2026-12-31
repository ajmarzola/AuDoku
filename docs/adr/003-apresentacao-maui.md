# ADR-003 — Adoção condicional do MAUI

Data da decisão: 30/12/2026. Estado: aprovada condicionalmente; prova de conceito pendente.

## Contexto

O AuDoku não exige física ou ambientes 3D. MAUI favorece produtividade, mas a aparência de CRUD e o esforço de customização são riscos relevantes.

## Decisão

Iniciar com .NET MAUI 11 e Microsoft.Maui.Graphics para renderização personalizada, sem game engine completa. Usar MVVM quando aplicável. MonoGame é a alternativa aprovada caso o MAUI não atenda às expectativas. A avaliação deve ocorrer cedo, antes de investimento substancial na interface.

## Validação e consequências

Avaliar em Android físico a identidade visual de jogo casual, fluidez, resposta ao toque, áudio, háptica, acessibilidade, adaptação a telas e esforço de manutenção. Limitações relevantes, aparência de CRUD persistente ou customizações desproporcionais justificam reconsideração. O escopo detalhado e critérios mensuráveis serão definidos na atividade da PoC.

Em caso de migração, substituir a apresentação preservando Core, Tests e Tools conforme [ADR-002](002-isolamento-motor-logico.md). Não manter duas implementações em paralelo. A tela provisória e os builds Debug da entrega 001 não validam a experiência visual nem encerram este ADR.
