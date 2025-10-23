# Concessão de Badges por Missão (TDD)

Este repositório contém o domínio puro e a suíte de testes para a regra de concessão de badges no contexto acadêmico/gamificado.

## Estrutura

- `src/Gamification.Domain`: domínio com VOs, políticas, serviço e ports (interfaces)
- `tests/Gamification.Domain.Tests`: projeto xUnit cobrindo as regras de negócio

## Como rodar

Pré-requisitos: .NET SDK 8 instalado e PowerShell.

1. Crie um arquivo de solução e adicione os projetos (opcional, apenas para conveniência):

```powershell
# na raiz do workspace
dotnet new sln -n Gamification
sln add .\src\Gamification.Domain\Gamification.Domain.csproj
sln add .\tests\Gamification.Domain.Tests\Gamification.Domain.Tests.csproj
```

2. Executar os testes:

```powershell
# restaure e rode
dotnet restore
dotnet test
```

Caso esteja atrás de proxy/firewall, rode `dotnet nuget list source` e configure as fontes conforme necessário.

## Decisões de Design

- Arquitetura hexagonal: domínio puro depende apenas de interfaces (`Ports`).
- `BonusPolicy` é uma função pura: recebe datas e pesos de XP e devolve `XpAmount` e a justificativa textual.
- Idempotência:
  - Se `requestId` for enviado, consulta/retorna o primeiro resultado.
  - Sem `requestId`, a chave natural (studentId, missionId, themeId, badgeSlug) evita duplicidade.
- Atomicidade: a porta de escrita expõe `SaveAtomicAsync` (badge + XP + log em uma operação). Em produção, o adapter implementa transação.
- Auditoria: `RewardLog` registra `source = 'mission_completion'` e `reason` vindo da política.

## Backlog Coberto

- Concessão única, elegibilidade, janelas de bônus (integral/reduzida/fora da janela), idempotência com `requestId`, auditoria.

## Possíveis Extensões

- Multi-badges por mesma missão (chaves distintas por slug já suportam).
- Persistência real (EF/DB): implementar adapters das `Ports` e testes de integração.

## Limitações

- Os fakes de idempotência com `requestId` memorizam o resultado via helper de teste (no mundo real, persistir por request).
- Algumas mensagens de erro são simples; refine se necessário para UX.