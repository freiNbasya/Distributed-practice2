namespace EvolutionaryArchitecture.Fitnet.Passes.Domain;

public sealed class Pass
{
    public Guid Id { get; }
    public Guid CustomerId { get; }
    public DateTimeOffset From { get; }
    public DateTimeOffset To { get; private set; }

    private Pass(Guid id, Guid customerId, DateTimeOffset from, DateTimeOffset to)
    {
        Id = id;
        CustomerId = customerId;
        From = from;
        To = to;
    }

    public static Pass Register(Guid customerId, DateTimeOffset from, DateTimeOffset to) =>
        new(Guid.NewGuid(), customerId, from, to);

    public void MarkAsExpired(DateTimeOffset now) => To = now;
}
