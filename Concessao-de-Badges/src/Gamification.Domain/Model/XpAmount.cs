namespace Gamification.Domain.Model;

/// <summary>
/// Valor-objeto para XP. Não permite valores negativos.
/// </summary>
public readonly struct XpAmount : IEquatable<XpAmount>
{
    public int Value { get; }
    public XpAmount(int value)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "XP não pode ser negativo");
        Value = value;
    }

    public static XpAmount Zero => new(0);

    public bool Equals(XpAmount other) => Value == other.Value;
    public override bool Equals(object? obj) => obj is XpAmount other && Equals(other);
    public override int GetHashCode() => Value;
    public static bool operator ==(XpAmount a, XpAmount b) => a.Equals(b);
    public static bool operator !=(XpAmount a, XpAmount b) => !a.Equals(b);
    public static XpAmount operator +(XpAmount a, XpAmount b) => new(a.Value + b.Value);
    public override string ToString() => Value.ToString();
}
