using Cendrite.Message.Contracts.Abstractions;

namespace Cendrite.Message.Contracts.Messages.AccountStore;

public sealed class CreateAccountStoreMessage : IBaseMessage
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Guid Id { get; } = Guid.NewGuid();
    public required Guid CorrelationId { get; init; }
    public Guid? CausationId { get; init; } = null;
    public required Guid UserId { get; init; }
    public required byte[] Ciphertext { get; init; }
    public required byte[] RecoveryBox { get; init; }
}
