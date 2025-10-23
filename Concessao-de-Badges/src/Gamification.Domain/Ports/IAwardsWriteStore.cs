using Gamification.Domain.Model;

namespace Gamification.Domain.Ports;

public interface IAwardsWriteStore
{
    // Grava badge + xp + log de forma atômica
    Task SaveAtomicAsync(
        Guid studentId,
        Guid missionId,
        string themeId,
        Badge badge,
        XpAmount xp,
        RewardLog log,
        CancellationToken ct = default);
}
