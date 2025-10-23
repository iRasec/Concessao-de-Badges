using Gamification.Domain.Model;

namespace Gamification.Domain.Ports;

public interface IAwardsReadStore
{
    // Verifica se missão existe e foi concluída por estudante
    Task<bool> MissionCompletedAsync(Guid studentId, Guid missionId, CancellationToken ct = default);

    // Verifica se a mesma badge já foi concedida (unicidade)
    Task<bool> BadgeAlreadyAwardedAsync(Guid studentId, Guid missionId, string badgeSlug, CancellationToken ct = default);

    // Datas do tema usadas para política de bônus
    Task<(DateTimeOffset? bonusStartDate, DateTimeOffset? bonusFullWeightEndDate, DateTimeOffset? bonusFinalDate)> GetThemeBonusDatesAsync(string themeId, CancellationToken ct = default);

    // Verifica se já existe resultado para requestId (idempotência baseada em request)
    Task<(bool found, XpAmount xp, string logReason)> FindAwardResultByRequestIdAsync(Guid requestId, CancellationToken ct = default);
}
