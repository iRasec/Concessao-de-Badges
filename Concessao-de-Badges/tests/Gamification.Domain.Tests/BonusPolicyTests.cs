using Gamification.Domain.Policies;
using Xunit;

namespace Gamification.Domain.Tests;

public class BonusPolicyTests
{
    [Fact]
    public void Ate_FullWeightEndDate_concede_integral()
    {
        var now = DateTimeOffset.UtcNow;
        var r = BonusPolicy.Evaluate(new BonusPolicy.Input(
            Now: now,
            BonusStartDate: now.AddDays(-5),
            BonusFullWeightEndDate: now.AddDays(1),
            BonusFinalDate: now.AddDays(5),
            XpBase: 0, XpFullWeight: 100, XpReducedWeight: 50));
    Assert.Equal(100, r.Xp.Value);
    Assert.Contains("integral", r.Reason);
    }

    [Fact]
    public void Entre_FullWeightEnd_e_FinalDate_concede_reduzido()
    {
        var now = DateTimeOffset.UtcNow;
        var r = BonusPolicy.Evaluate(new BonusPolicy.Input(
            Now: now,
            BonusStartDate: now.AddDays(-5),
            BonusFullWeightEndDate: now.AddDays(-1),
            BonusFinalDate: now.AddDays(2),
            XpBase: 0, XpFullWeight: 100, XpReducedWeight: 50));
    Assert.Equal(50, r.Xp.Value);
    Assert.Contains("reduzida", r.Reason);
    }
}
