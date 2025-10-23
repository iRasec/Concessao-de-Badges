using Gamification.Domain.Awards;
using Gamification.Domain.Model;
using Gamification.Domain.Tests.Fakes;
using Xunit;
using Gamification.Domain;

namespace Gamification.Domain.Tests;

public class AwardBadgeServiceTests
{
    private static AwardBadgeService Svc(InMemoryAwardsStore store)
        => new(store, store);

    private static AwardBadgeService.Request Req(DateTimeOffset now, Guid? requestId = null)
        => new(
            StudentId: Guid.NewGuid(),
            MissionId: Guid.NewGuid(),
            ThemeId: "theme-1",
            Badge: new Badge("mission-badge", "Mission Badge"),
            Now: now,
            XpBase: 0,
            XpFullWeight: 100,
            XpReducedWeight: 50,
            RequestId: requestId);

    [Fact]
    public async Task ConcederBadge_quando_missao_concluida_concede_uma_unica_vez()
    {
        var store = new InMemoryAwardsStore();
        var svc = Svc(store);
        var now = DateTimeOffset.UtcNow;
        var req = Req(now);

        var resp = await svc.ConcederAsync(req);
                Assert.True(resp.Success);

        // Tentar conceder novamente deve falhar pela unicidade
        await Assert.ThrowsAsync<DuplicateAwardException>(() => svc.ConcederAsync(req));
    }

    [Fact]
    public async Task ConcederBadge_falha_na_gravacao_nao_deve_gerar_efeitos_parciais()
    {
        var read = new InMemoryAwardsStore();
        var write = new InMemoryAwardsStore.ThrowingWriter();
        var svc = new AwardBadgeService(read, write);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.ConcederAsync(Req(DateTimeOffset.UtcNow)));

                Assert.Empty(read.Logs); // gravação atômica deve abortar tudo
    }

    [Fact]
    public async Task ConcederBadge_sem_concluir_missao_deve_falhar()
    {
        var store = new InMemoryAwardsStore { MissionExistsAndCompleted = false };
        var svc = Svc(store);
        await Assert.ThrowsAsync<EligibilityNotSatisfiedException>(() => svc.ConcederAsync(Req(DateTimeOffset.UtcNow)));
    }

    [Fact]
    public async Task ConcederBadge_ate_bonusFullWeightEndDate_concede_bonus_integral()
    {
        var store = new InMemoryAwardsStore
        {
            BonusDates = (start: DateTimeOffset.UtcNow.AddDays(-3), full: DateTimeOffset.UtcNow.AddDays(1), final: DateTimeOffset.UtcNow.AddDays(5))
        };
        var svc = Svc(store);
        var resp = await svc.ConcederAsync(Req(DateTimeOffset.UtcNow));
                Assert.Equal(100, resp.Xp.Value);
                Assert.Contains("integral", resp.Reason);
    }

    [Fact]
    public async Task ConcederBadge_entre_fullWeight_e_finalDate_concede_bonus_reduzido()
    {
        var now = DateTimeOffset.UtcNow;
        var store = new InMemoryAwardsStore
        {
            BonusDates = (start: now.AddDays(-10), full: now.AddDays(-1), final: now.AddDays(3))
        };
        var svc = Svc(store);
        var resp = await svc.ConcederAsync(Req(now));
                Assert.Equal(50, resp.Xp.Value);
                Assert.Contains("reduzida", resp.Reason);
    }

    [Fact]
    public async Task ConcederBadge_apos_bonusFinalDate_nao_concede_bonus_mas_concede_badge()
    {
        var now = DateTimeOffset.UtcNow;
        var store = new InMemoryAwardsStore
        {
            BonusDates = (start: now.AddDays(-10), full: now.AddDays(-5), final: now.AddDays(-1))
        };
        var svc = Svc(store);
        var resp = await svc.ConcederAsync(Req(now));
                Assert.Equal(0, resp.Xp.Value);
                Assert.Contains("fora da janela", resp.Reason);
    }

    [Fact]
    public async Task ConcederBadge_registra_auditoria_com_contexto_da_acao()
    {
        var store = new InMemoryAwardsStore();
        var svc = Svc(store);
        var now = DateTimeOffset.UtcNow;
        var req = Req(now);
        _ = await svc.ConcederAsync(req);
                Assert.Single(store.Logs);
                var log = store.Logs[0];
                Assert.Equal("mission_completion", log.Source);
                Assert.False(string.IsNullOrWhiteSpace(log.Reason));
    }

    [Fact]
    public async Task ConcederBadge_requisicao_repetida_com_requestId_igual_nao_duplica()
    {
        var store = new InMemoryAwardsStore();
        var svc = Svc(store);
        var rid = Guid.NewGuid();
        var req = Req(DateTimeOffset.UtcNow, rid);

        var first = await svc.ConcederAsync(req);
        // Memoriza resultado como se o adaptador persistisse vinculado ao requestId
        store.RememberRequest(rid, first.Xp, first.Reason);

        var second = await svc.ConcederAsync(req);
                Assert.Equal(first.Xp, second.Xp);
                Assert.Equal(first.Reason, second.Reason);

    // Ainda deve existir apenas um registro de persistência (sem duplicação)
    Assert.Single(store.Logs);
    }
}
