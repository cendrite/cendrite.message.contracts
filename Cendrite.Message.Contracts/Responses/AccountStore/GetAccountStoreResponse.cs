using Cendrite.Message.Contracts.Abstractions;

namespace Cendrite.Message.Contracts.Responses.AccountStore;

public sealed record GetAccountStoreResponse : IResponse
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Guid Id { get; } = Guid.NewGuid();
    public required Guid CorrelationId { get; init; }
    public Guid? CausationId { get; init; } = null;
    public bool IsSuccess { get; init; } = true;
    public string? Error { get; init; } = null;
    public int Version { get; init; }
    public byte[] Ciphertext { get; init; } = [];
    public byte[] RecoveryBox { get; init; } = [];
}
