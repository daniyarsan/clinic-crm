namespace NoShow.SharedKernel;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}