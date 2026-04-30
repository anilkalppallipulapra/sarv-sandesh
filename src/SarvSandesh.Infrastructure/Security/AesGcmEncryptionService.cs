using System.Buffers;
using System.Security.Cryptography;
using SarvSandesh.Domain.Interfaces;

namespace SarvSandesh.Infrastructure.Security
{
    internal sealed class AesGcmEncryptionService : IEncryptionService
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;

        private readonly byte[] _key;

        internal AesGcmEncryptionService(IKeyProtector keyProtector, ReadOnlySpan<byte> protectedKeyMaterial)
        {
            _key = keyProtector.Unprotect(protectedKeyMaterial);
        }

        public ValueTask<byte[]> EncryptAsync(ReadOnlyMemory<byte> plaintext, ReadOnlyMemory<byte> associatedData, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
            byte[] cipherText = ArrayPool<byte>.Shared.Rent(plaintext.Length);
            byte[] tag = ArrayPool<byte>.Shared.Rent(TagSize);

            try
            {
                using AesGcm aes = new(_key, TagSize);
                aes.Encrypt(nonce, plaintext.Span, cipherText.AsSpan(0, plaintext.Length), tag.AsSpan(0, TagSize), associatedData.Span);

                byte[] payload = new byte[NonceSize + TagSize + plaintext.Length];
                nonce.CopyTo(payload, 0);
                tag.AsSpan(0, TagSize).CopyTo(payload.AsSpan(NonceSize));
                cipherText.AsSpan(0, plaintext.Length).CopyTo(payload.AsSpan(NonceSize + TagSize));
                return ValueTask.FromResult(payload);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(cipherText, clearArray: true);
                ArrayPool<byte>.Shared.Return(tag, clearArray: true);
            }
        }

        public ValueTask<byte[]> DecryptAsync(ReadOnlyMemory<byte> payload, ReadOnlyMemory<byte> associatedData, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (payload.Length < NonceSize + TagSize)
            {
                throw new CryptographicException("Encrypted payload is invalid.");
            }

            ReadOnlySpan<byte> nonce = payload.Span[..NonceSize];
            ReadOnlySpan<byte> tag = payload.Span.Slice(NonceSize, TagSize);
            ReadOnlySpan<byte> cipherText = payload.Span[(NonceSize + TagSize)..];
            byte[] plainText = new byte[cipherText.Length];

            using AesGcm aes = new(_key, TagSize);
            aes.Decrypt(nonce, cipherText, tag, plainText, associatedData.Span);
            return ValueTask.FromResult(plainText);
        }
    }
}
