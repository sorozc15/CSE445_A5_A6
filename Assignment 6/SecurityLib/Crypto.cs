using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SecurityLib
{
    /// <summary>
    /// Encryption / decryption library (compiled into SecurityLib.dll).
    /// Uses AES-256 in CBC mode. The key is derived from a passphrase with PBKDF2,
    /// and a fresh random IV is generated for every encryption and stored in front
    /// of the ciphertext, so the same input encrypts to a different string each time.
    /// Output is Base64 so it can be stored safely in XML files.
    /// </summary>
    public static class Crypto
    {
        //default passphrase used by the application when no key is given
        private const string DefaultPassphrase = "CSE445-TaskManager-Key";

        //fixed salt for PBKDF2 key derivation (16 bytes)
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("CSE445_SaltValue");

        private const int KeySizeBytes = 32;   //256-bit key
        private const int IvSizeBytes = 16;    //AES block size
        private const int Iterations = 10000;

        //encrypts plain text with the default application key
        public static string Encrypt(string plainText)
        {
            return Encrypt(plainText, DefaultPassphrase);
        }

        //decrypts text produced by Encrypt() with the default application key
        public static string Decrypt(string cipherText)
        {
            return Decrypt(cipherText, DefaultPassphrase);
        }

        //encrypts plain text with a caller supplied passphrase
        public static string Encrypt(string plainText, string passphrase)
        {
            if (plainText == null) throw new ArgumentNullException("plainText");
            if (string.IsNullOrEmpty(passphrase)) throw new ArgumentException("Passphrase is required.", "passphrase");

            using (Aes aes = Aes.Create())
            {
                aes.Key = DeriveKey(passphrase);
                aes.GenerateIV();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var ms = new MemoryStream())
                {
                    //write the IV first so Decrypt can read it back
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] data = Encoding.UTF8.GetBytes(plainText);
                        cs.Write(data, 0, data.Length);
                        cs.FlushFinalBlock();
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        //decrypts text produced by Encrypt(plainText, passphrase)
        //throws CryptographicException if the key is wrong or the text was tampered with
        public static string Decrypt(string cipherText, string passphrase)
        {
            if (string.IsNullOrWhiteSpace(cipherText)) throw new ArgumentException("Cipher text is required.", "cipherText");
            if (string.IsNullOrEmpty(passphrase)) throw new ArgumentException("Passphrase is required.", "passphrase");

            byte[] all;
            try
            {
                all = Convert.FromBase64String(cipherText.Trim());
            }
            catch (FormatException)
            {
                throw new CryptographicException("Cipher text is not valid Base64.");
            }

            if (all.Length <= IvSizeBytes || (all.Length - IvSizeBytes) % IvSizeBytes != 0)
                throw new CryptographicException("Cipher text has an invalid length.");

            byte[] iv = new byte[IvSizeBytes];
            Buffer.BlockCopy(all, 0, iv, 0, IvSizeBytes);

            using (Aes aes = Aes.Create())
            {
                aes.Key = DeriveKey(passphrase);
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var ms = new MemoryStream(all, IvSizeBytes, all.Length - IvSizeBytes))
                using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (var reader = new StreamReader(cs, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        //returns true if the stored encrypted value decrypts to the given plain text
        //(used to check a login password against the value saved in Member.xml / Staff.xml)
        public static bool Matches(string plainText, string cipherText)
        {
            try
            {
                return Decrypt(cipherText) == plainText;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        //turns a passphrase into a 256-bit AES key
        private static byte[] DeriveKey(string passphrase)
        {
            using (var kdf = new Rfc2898DeriveBytes(passphrase, Salt, Iterations))
            {
                return kdf.GetBytes(KeySizeBytes);
            }
        }
    }
}
