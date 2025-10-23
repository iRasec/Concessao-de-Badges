using Gamification.Domain.Model;
using Gamification.Domain.Policies;
using Gamification.Domain.Ports;

namespace Gamification.Domain.Awards;

public sealed class AwardBadgeService(IAwardsReadStore read, IAwardsWriteStore write)
{
    public sealed record Request(
        Guid StudentId,
        Guid MissionId,
        string ThemeId,
        Badge Badge,
        DateTimeOffset Now,
        int XpBase,
        int XpFullWeight,
        int XpReducedWeight,
        Guid? RequestId = null
    );

    public sealed record Response(bool Success, XpAmount Xp, string Reason);

    public async Task<Response> ConcederAsync(Request req, CancellationToken ct = default)
    {
        // Idempotência por RequestId: retornar o primeiro resultado
        if (req.RequestId is Guid rid)
        {
            var existing = await read.FindAwardResultByRequestIdAsync(rid, ct);
            if (existing.found)
                return new Response(true, existing.xp, existing.logReason);
        }

        // Elegibilidade
        var completed = await read.MissionCompletedAsync(req.StudentId, req.MissionId, ct);
        if (!completed)
            throw new EligibilityNotSatisfiedException();

        // Unicidade (natural key)
        var duplicated = await read.BadgeAlreadyAwardedAsync(req.StudentId, req.MissionId, req.Badge.Slug, ct);
        if (duplicated)
            throw new DuplicateAwardException();

        // Datas do tema
        var (start, full, final) = await read.GetThemeBonusDatesAsync(req.ThemeId, ct);
        var policyInput = new BonusPolicy.Input(req.Now, start, full, final, req.XpBase, req.XpFullWeight, req.XpReducedWeight);
        var policyResult = BonusPolicy.Evaluate(policyInput);

        var log = new RewardLog(
            req.StudentId,
            req.MissionId,
            req.ThemeId,
            req.Badge.Slug,
            req.Now,
            Source: "mission_completion",
            Reason: policyResult.Reason,
            policyResult.Xp);

        // Gravação atômica
        await write.SaveAtomicAsync(req.StudentId, req.MissionId, req.ThemeId, req.Badge, policyResult.Xp, log, ct);

        return new Response(true, policyResult.Xp, policyResult.Reason);
    }
}
