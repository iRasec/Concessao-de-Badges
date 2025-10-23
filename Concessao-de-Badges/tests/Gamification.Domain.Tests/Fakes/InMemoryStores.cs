using Gamification.Domain.Model;
using Gamification.Domain.Ports;

namespace Gamification.Domain.Tests.Fakes;

public sealed class InMemoryAwardsStore : IAwardsReadStore, IAwardsWriteStore
{
    private readonly HashSet<(Guid studentId, Guid missionId, string badge)> _awarded = new();
    private readonly Dictionary<Guid, (XpAmount xp, string reason)> _byRequest = new();

    public bool MissionExistsAndCompleted { get; set; } = true;

    public (DateTimeOffset? start, DateTimeOffset? full, DateTimeOffset? final) BonusDates { get; set; }
        = (null, null, null);

    public List<RewardLog> Logs { get; } = new();

    public Task<bool> MissionCompletedAsync(Guid studentId, Guid missionId, CancellationToken ct = default)
        => Task.FromResult(MissionExistsAndCompleted);

    public Task<bool> BadgeAlreadyAwardedAsync(Guid studentId, Guid missionId, string badgeSlug, CancellationToken ct = default)
        => Task.FromResult(_awarded.Contains((studentId, missionId, badgeSlug)));

    public Task<(DateTimeOffset? bonusStartDate, DateTimeOffset? bonusFullWeightEndDate, DateTimeOffset? bonusFinalDate)> GetThemeBonusDatesAsync(string themeId, CancellationToken ct = default)
        => Task.FromResult((BonusDates.start, BonusDates.full, BonusDates.final));

    public Task<(bool found, XpAmount xp, string logReason)> FindAwardResultByRequestIdAsync(Guid requestId, CancellationToken ct = default)
    {
        if (_byRequest.TryGetValue(requestId, out var r))
            return Task.FromResult((true, r.xp, r.reason));
        return Task.FromResult((false, XpAmount.Zero, string.Empty));
    }

    public Task SaveAtomicAsync(Guid studentId, Guid missionId, string themeId, Badge badge, XpAmount xp, RewardLog log, CancellationToken ct = default)
    {
        _awarded.Add((studentId, missionId, badge.Slug));
        Logs.Add(log);
        // Se o log tiver sido originado por uma request id, não temos esse campo aqui; os testes setarão via método helper abaixo.
        return Task.CompletedTask;
    }

    public void RememberRequest(Guid requestId, XpAmount xp, string reason)
        => _byRequest[requestId] = (xp, reason);

    public sealed class ThrowingWriter : IAwardsWriteStore
    {
        public Task SaveAtomicAsync(Guid studentId, Guid missionId, string themeId, Badge badge, XpAmount xp, RewardLog log, CancellationToken ct = default)
            => throw new InvalidOperationException("falha simulada na gravação atômica");
    }
}
