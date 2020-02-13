using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Verisoft.CardixNET.TMS.Common
{
    //string plain = "Something you want to keep private with Triple DES";
    //string encrypted = CipherUtility.Encrypt<TripleDESCryptoServiceProvider>(plain, "password", "salt");
    //string decrypted = CipherUtility.Decrypt<TripleDESCryptoServiceProvider>(encrypted, "password", "salt");
    public sealed class Cipher
    {
        private Cipher()
        {

        }

        private static Cipher instance = null;

        public static Cipher Utility
        {
            get
            {
                if (instance == null)
                {
                    instance = new Cipher();
                }
                return instance;
            }
        }

        public  string Encrypt<T>(string value, string password, string salt) where T : SymmetricAlgorithm, new()
        {
            if (!string.IsNullOrEmpty(value))
            {
                DeriveBytes rgb = new Rfc2898DeriveBytes(password, Encoding.Unicode.GetBytes(salt));
                SymmetricAlgorithm algorithm = new T();
                byte[] rgbKey = rgb.GetBytes(algorithm.KeySize >> 3);
                byte[] rgbIV = rgb.GetBytes(algorithm.BlockSize >> 3);
                ICryptoTransform transform = algorithm.CreateEncryptor(rgbKey, rgbIV);
                using (MemoryStream buffer = new MemoryStream())
                {
                    using (CryptoStream stream = new CryptoStream(buffer, transform, CryptoStreamMode.Write))
                    {
                        using (StreamWriter writer = new StreamWriter(stream, Encoding.Unicode))
                        {
                            writer.Write(value);
                        }
                    }
                    return Convert.ToBase64String(buffer.ToArray());
                }
            }
            return string.Empty;
        }

        public  string Decrypt<T>(string text, string password, string salt) where T : SymmetricAlgorithm, new()
        {
            if (!string.IsNullOrEmpty(text))
            {
                DeriveBytes rgb = new Rfc2898DeriveBytes(password, Encoding.Unicode.GetBytes(salt));
                SymmetricAlgorithm algorithm = new T();
                byte[] rgbKey = rgb.GetBytes(algorithm.KeySize >> 3);
                byte[] rgbIV = rgb.GetBytes(algorithm.BlockSize >> 3);
                ICryptoTransform transform = algorithm.CreateDecryptor(rgbKey, rgbIV);
                using (MemoryStream buffer = new MemoryStream(Convert.FromBase64String(text)))
                {
                    using (CryptoStream stream = new CryptoStream(buffer, transform, CryptoStreamMode.Read))
                    {
                        using (StreamReader reader = new StreamReader(stream, Encoding.Unicode))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                }
            }
            return string.Empty;
        }
    }
}