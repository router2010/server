using System;
using System.Security.Cryptography;
using System.Text;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper
{
    public static class CryptographyHelper
    {
        public enum Alghorithm : byte
        {
            DES = 1,
            DES3
        }

        public static byte[] Decrypt(Alghorithm cryptoAlghorithm, ref byte[] message, byte[] key, byte[] iv)
        {
            if (message == null)
            {
                throw new ArgumentException("Empty message", "message");
            }
            if ((message.Length % 8) != 0)
            {
                throw new ArgumentException("Incorrect message length", "message");
            }
            if (key == null)
            {
                throw new ArgumentNullException("key", "No key is provided");
            }
            if (key.Length != (byte)cryptoAlghorithm * 8)
            {
                throw new ArgumentException("Invalid key length", "key");
            }
            if (iv == null)
            {
                throw new ArgumentNullException("iv", "No IV is provided");
            }
            if (iv.Length != 8)
            {
                throw new ArgumentException("Invalid IV length", "iv");
            }
            byte[] locBa = new byte[5120];
            ICryptoTransform cryptor = null;
            switch (cryptoAlghorithm)
            {
                case Alghorithm.DES:
                    DESCryptoServiceProvider descsp = new DESCryptoServiceProvider
                    {
                        Mode = CipherMode.CBC,
                        Padding = PaddingMode.Zeros
                    };
                    cryptor = descsp.CreateDecryptor(key, iv);
                    break;
                case Alghorithm.DES3:
                    TripleDESCryptoServiceProvider des3Csp = new TripleDESCryptoServiceProvider
                    {
                        Mode = CipherMode.CBC,
                        Padding = PaddingMode.Zeros
                    };
                    cryptor = des3Csp.CreateDecryptor(key, iv);
                    break;
            }
            if (cryptor != null)
            {
                int cryptLen = cryptor.TransformBlock(message, 0, message.Length, locBa, 0);
                Array.Resize(ref locBa, cryptLen);
            }
            return (locBa);
        }

        public static byte[] Encrypt(Alghorithm cryptoAlghorithm, ref byte[] message, byte[] key, byte[] iv)
        {
            int divRem;

            if (message == null)
            {
                throw new ArgumentException("Empty message", "message");
            }
            if (key == null)
            {
                throw new ArgumentNullException("key", "No key is provided");
            }
            if (key.Length != (byte)cryptoAlghorithm * 8)
            {
                throw new ArgumentException("Invalid key length", "key");
            }
            if (iv == null)
            {
                throw new ArgumentNullException("iv", "No IV is provided");
            }
            if (iv.Length != 8)
            {
                throw new ArgumentException("Invalid IV length", "iv");
            }
            byte[] locBA = new byte[5120];
            ICryptoTransform cryptor = null;
            switch (cryptoAlghorithm)
            {
                case Alghorithm.DES:
                    DESCryptoServiceProvider descsp = new DESCryptoServiceProvider
                    {
                        Mode = CipherMode.CBC,
                        Padding = PaddingMode.PKCS7
                    };
                    cryptor = descsp.CreateEncryptor(key, iv);
                    break;
                case Alghorithm.DES3:
                    TripleDESCryptoServiceProvider des3CSP = new TripleDESCryptoServiceProvider
                    {
                        Mode = CipherMode.CBC,
                        Padding = PaddingMode.PKCS7
                    };
                    cryptor = des3CSP.CreateEncryptor(key, iv);
                    break;
            }
            Math.DivRem(message.Length, 8, out divRem);
            if (divRem != 0)
            {
                divRem = 8 - divRem;
                short ml1 = (short)message.Length;
                Array.Resize(ref message, message.Length + divRem);
                for (short i = ml1; i < message.Length; i++)
                {
                    message[i] = (byte)divRem;
                }
            }
            if (cryptor != null)
            {
                int cryptLen = cryptor.TransformBlock(message, 0, message.Length, locBA, 0);
                Array.Resize(ref locBA, cryptLen);
            }
            return (locBA);
        }

        public static string CreateMd5(string input)
        {
            var md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            
            var sb = new StringBuilder();
            foreach (byte t in hashBytes)
            {
                sb.Append(t.ToString("X2"));
            }
            return sb.ToString().ToUpper();
        }
    }
}
