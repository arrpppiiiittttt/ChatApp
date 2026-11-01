namespace AIChat.Domain.Primitives;

public abstract record DomainEvent(Guid Id, DateTime OccurredOn);
