namespace Gamification.Domain.Model;

public sealed record RewardLog(
    Guid StudentId,
    Guid MissionId,
    string ThemeId,
    string BadgeSlug,
    DateTimeOffset OccurredAt,
    string Source,
    string Reason,
    XpAmount Xp
);
