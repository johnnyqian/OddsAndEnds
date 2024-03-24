using System.Diagnostics.Contracts;

namespace Cryptography
{
    /// <summary>
    /// https://en.wikipedia.org/wiki/XXTEA
    /// In cryptography, Corrected Block TEA (often referred to as XXTEA) is a block cipher
    /// designed to correct weaknesses in the original Block TEA.
    /// </summary>
    public static class XXTEA
    {
        const uint delta = 0x9E3779B9;

        public static byte[] Encrypt(byte[] buffer, byte[] key)
        {
            Contract.Requires(buffer != null && buffer.Length > 0);
            Contract.Requires(key != null && key.Length > 0);

            return InternalEncrypt(buffer.ToUInt32Array(), key.ToUInt32Array()).ToByteArray();
        }

        public static byte[] Decrypt(byte[] buffer, byte[] key)
        {
            Contract.Requires(buffer != null && buffer.Length > 0);
            Contract.Requires(key != null && key.Length > 0);

            return InternalDecrypt(buffer.ToUInt32Array(), key.ToUInt32Array()).ToByteArray();
        }

        private static uint[] InternalEncrypt(uint[] v, uint[] k)
        {
            int n = v.Length;

            uint z = v[n - 1], y = v[0], sum = 0, e;
            int p, q = 6 + 52 / n;

            while (q-- > 0)
            {
                sum = unchecked(sum + delta);
                e = (sum >> 2) & 3;

                for (p = 0; p < n - 1; p++)
                {
                    y = v[p + 1];
                    z = unchecked(v[p] += (z >> 5 ^ y << 2) + (y >> 3 ^ z << 4) ^ (sum ^ y) + (k[p & 3 ^ e] ^ z));
                }

                y = v[0];
                z = unchecked(v[n - 1] += (z >> 5 ^ y << 2) + (y >> 3 ^ z << 4) ^ (sum ^ y) + (k[p & 3 ^ e] ^ z));
            }

            return v;
        }

        private static uint[] InternalDecrypt(uint[] v, uint[] k)
        {
            int n = v.Length;

            uint z = v[n - 1], y = v[0], sum = 0, e;
            int p, q = 6 + 52 / n;

            sum = unchecked((uint)(q * delta));
            while (sum != 0)
            {
                e = (sum >> 2) & 3;
                for (p = n - 1; p > 0; p--)
                {
                    z = v[p - 1];
                    y = unchecked(v[p] -= (z >> 5 ^ y << 2) + (y >> 3 ^ z << 4) ^ (sum ^ y) + (k[p & 3 ^ e] ^ z));
                }

                z = v[n - 1];
                y = unchecked(v[0] -= (z >> 5 ^ y << 2) + (y >> 3 ^ z << 4) ^ (sum ^ y) + (k[p & 3 ^ e] ^ z));
                sum -= delta;
            }

            return v;
        }

        private static uint[] ToUInt32Array(this byte[] buffer)
        {
            int n = (buffer.Length & 3) == 0 ? (buffer.Length >> 2) : (buffer.Length >> 2) + 1;
            uint[] result = new uint[n];

            for (int i = 0; i < buffer.Length; i++)
            {
                result[i >> 2] |= (uint)buffer[i] << ((i & 3) << 3);
            }

            return result;
        }

        private static byte[] ToByteArray(this uint[] buffer)
        {
            int n = buffer.Length;
            byte[] result = new byte[n << 2];

            for (int i = 0; i < n; i++)
            {
                result[i] = (byte)(buffer[i >> 2] >> ((i & 3) << 3));
            }

            return result;
        }
    }
}
