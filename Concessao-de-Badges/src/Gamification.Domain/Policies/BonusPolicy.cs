using Gamification.Domain.Model;

namespace Gamification.Domain.Policies;

public static class BonusPolicy
{
    public sealed record Input(
        DateTimeOffset Now,
        DateTimeOffset? BonusStartDate,
        DateTimeOffset? BonusFullWeightEndDate,
        DateTimeOffset? BonusFinalDate,
        int XpBase,
        int XpFullWeight,
        int XpReducedWeight
    );

    public sealed record Result(XpAmount Xp, string Reason);

    public static Result Evaluate(Input inp)
    {
        // Validações básicas de datas incoerentes
        if (inp.BonusStartDate is { } s && inp.BonusFinalDate is { } f && s > f)
            throw new InvalidOperationException("Configuração inválida: bonusStartDate > bonusFinalDate");
        if (inp.BonusFullWeightEndDate is { } fw && inp.BonusFinalDate is { } ffw && fw > ffw)
            throw new InvalidOperationException("Configuração inválida: bonusFullWeightEndDate > bonusFinalDate");

        var now = inp.Now;

        // Sem política definida: apenas XP base
        if (inp.BonusStartDate is null && inp.BonusFinalDate is null && inp.BonusFullWeightEndDate is null)
            return new Result(new XpAmount(inp.XpBase), "sem política de bônus");

        // Até full weight end date: bônus integral
        if (inp.BonusFullWeightEndDate is { } endFull && now <= endFull)
            return new Result(new XpAmount(inp.XpFullWeight), "janela integral");

        // Entre full weight end e final date: bônus reduzido
        if (inp.BonusFullWeightEndDate is { } end && inp.BonusFinalDate is { } final && now > end && now <= final)
            return new Result(new XpAmount(inp.XpReducedWeight), "janela reduzida");

        // Após final: sem bônus, mas badge pode ser concedida
        if (inp.BonusFinalDate is { } finalOnly && now > finalOnly)
            return new Result(new XpAmount(inp.XpBase), "fora da janela de bônus");

        // Antes de BonusStartDate: usar base
        if (inp.BonusStartDate is { } start && now < start)
            return new Result(new XpAmount(inp.XpBase), "antes da janela");

        // Caso geral: base
        return new Result(new XpAmount(inp.XpBase), "regra padrão");
    }
}
