namespace SarvSandesh.Domain.Interfaces;

public interface IEncryptionService
{
    ValueTask<byte[]> EncryptAsync(ReadOnlyMemory<byte> plaintext, ReadOnlyMemory<byte> associatedData, CancellationToken cancellationToken = default);

    ValueTask<byte[]> DecryptAsync(ReadOnlyMemory<byte> payload, ReadOnlyMemory<byte> associatedData, CancellationToken cancellationToken = default);
}
