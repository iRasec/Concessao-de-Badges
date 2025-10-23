namespace Gamification.Domain;

public class DomainException(string message) : Exception(message);

public sealed class EligibilityNotSatisfiedException : DomainException
{
    public EligibilityNotSatisfiedException() : base("Elegibilidade não satisfeita: missão não concluída") {}
}

public sealed class DuplicateAwardException : DomainException
{
    public DuplicateAwardException() : base("Unicidade violada: badge já concedida para este estudante nesta missão") {}
}
