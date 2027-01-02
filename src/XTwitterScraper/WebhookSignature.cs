// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Security.Cryptography;
using System.Text;

namespace XTwitterScraper;

/// <summary>
/// Verifies Xquik webhook HMAC-SHA256 signatures using constant-time comparison.
/// </summary>
public static class WebhookSignature
{
    const string Sha256Prefix = "sha256=";

    /// <summary>
    /// Verifies an HMAC-SHA256 signature header against a raw payload using <paramref name="secret"/>.
    /// Accepts signatures with or without the <c>sha256=</c> prefix.
    /// </summary>
    public static bool Verify(ReadOnlySpan<byte> payload, string signatureHeader, string secret)
    {
        if (string.IsNullOrEmpty(signatureHeader) || string.IsNullOrEmpty(secret))
        {
            return false;
        }

        var provided = signatureHeader.StartsWith(Sha256Prefix, StringComparison.OrdinalIgnoreCase)
            ? signatureHeader.Substring(Sha256Prefix.Length)
            : signatureHeader;
        if (provided.Length != 64)
        {
            return false;
        }

        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = payload.ToArray();
        byte[] computedHash;
        using (var hmac = new HMACSHA256(keyBytes))
        {
            computedHash = hmac.ComputeHash(payloadBytes);
        }

        var expectedHex = ToLowerHexAscii(computedHash);
        var providedHex = Encoding.ASCII.GetBytes(provided.ToLowerInvariant());
        if (providedHex.Length != expectedHex.Length)
        {
            return false;
        }

        return FixedTimeEquals(expectedHex, providedHex);
    }

    /// <summary>
    /// Verifies an HMAC-SHA256 signature header against a UTF-8 payload string.
    /// </summary>
    public static bool Verify(string payload, string signatureHeader, string secret)
    {
        if (payload == null)
        {
            return false;
        }

        return Verify(Encoding.UTF8.GetBytes(payload), signatureHeader, secret);
    }

    /// <summary>
    /// Verifies an Xquik signed webhook delivery header computed over <c>{timestamp}.{nonce}.{payload}</c>.
    /// </summary>
    public static bool Verify(
        ReadOnlySpan<byte> payload,
        string signatureHeader,
        string secret,
        string timestamp,
        string nonce
    )
    {
        if (string.IsNullOrEmpty(timestamp) || string.IsNullOrEmpty(nonce))
        {
            return false;
        }

        var prefixBytes = Encoding.UTF8.GetBytes($"{timestamp}.{nonce}.");
        var combined = new byte[prefixBytes.Length + payload.Length];
        Buffer.BlockCopy(prefixBytes, 0, combined, 0, prefixBytes.Length);
        payload.CopyTo(combined.AsSpan(prefixBytes.Length));
        return Verify(combined, signatureHeader, secret);
    }

    /// <summary>
    /// Verifies an Xquik signed webhook delivery header computed over <c>{timestamp}.{nonce}.{payload}</c>.
    /// </summary>
    public static bool Verify(
        string payload,
        string signatureHeader,
        string secret,
        string timestamp,
        string nonce
    )
    {
        if (payload == null)
        {
            return false;
        }

        return Verify(Encoding.UTF8.GetBytes(payload), signatureHeader, secret, timestamp, nonce);
    }

    static byte[] ToLowerHexAscii(byte[] bytes)
    {
        const string hex = "0123456789abcdef";
        var result = new byte[bytes.Length * 2];
        for (var i = 0; i < bytes.Length; i++)
        {
            var b = bytes[i];
            result[i * 2] = (byte)hex[b >> 4];
            result[i * 2 + 1] = (byte)hex[b & 0x0f];
        }
        return result;
    }

    static bool FixedTimeEquals(byte[] left, byte[] right)
    {
#if NET
        return CryptographicOperations.FixedTimeEquals(left, right);
#else
        var diff = 0;
        for (var i = 0; i < left.Length; i++)
        {
            diff |= left[i] ^ right[i];
        }
        return diff == 0;
#endif
    }
}
