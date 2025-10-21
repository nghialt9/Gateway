using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Parameters;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Library.Global
{
    using System.IO;

    using Org.BouncyCastle.Crypto;
    using Org.BouncyCastle.Crypto.Encodings;
    using Org.BouncyCastle.Crypto.Engines;
    using Org.BouncyCastle.OpenSsl;
    using Org.BouncyCastle.Security;

    public static class CryptographyBase
    {
        /// <summary>
        ///     Gets the default encoding.
        /// </summary>
        /// <value>
        ///     The default encoding.
        /// </value>
        private static Encoding DefaultEncoding => Encoding.Default;

        internal static class SymmetricProviderEnum
        {
            public static readonly Type TripleDES = typeof(TripleDESCryptoServiceProvider);
            public static readonly Type Aes = typeof(AesCryptoServiceProvider);
        }

        public static class SymmetricAlgorithmEnum
        {
            public const string TripleDES = "daa132bf11703d8ba0efe2f55a68a91d";
            public const string Aes = "d23347dedc313687b1e346dd0b93acfd";
        }


        internal static class HashProviderEnum
        {
            public static readonly Type MD5 = typeof(MD5CryptoServiceProvider);
            public static readonly Type SHA1 = typeof(SHA1CryptoServiceProvider);
            public static readonly Type SHA256 = typeof(SHA256CryptoServiceProvider);
            public static readonly Type SHA384 = typeof(SHA384CryptoServiceProvider);
            public static readonly Type SHA512 = typeof(SHA512CryptoServiceProvider);
            public static readonly Type HMACMD5 = typeof(HMACMD5);
            public static readonly Type HMACSHA1 = typeof(HMACSHA1);
            public static readonly Type HMACSHA256 = typeof(HMACSHA256);
        }

        public static class HashAlgorithmEnum
        {
            public const string MD5 = "d2548bf2801a36af88001f11fbf54361";
            public const string SHA1 = "fc13a7d5e2b337bab8077fa6238284d5";
            public const string SHA256 = "5f94830f94ed3788abad298e40367b5b";
            public const string SHA384 = "9d51bac9a8603b508a604cb3efcd6379";
            public const string SHA512 = "3a882ac7bc633525b777c89c0d9c2d05";
            public const string HMACMD5 = "a7eddcb560433988921c25e3dee6322b";
            public const string HMACSHA1 = "00b01b2eb1fe33a6ad4057de8358dc7d";
            public const string HMACSHA256 = "2c3148998f993041a49d2f6afc0e6296";
        }


        public static class TripleDESKeySizeEnum
        {
            public const int Length128 = 128;
            public const int Length192 = 192;
        }

        public static class AesKeySizeEnum
        {
            public const int Length128 = 128;
            public const int Length192 = 192;
            public const int Length256 = 256;
        }


        private static readonly Dictionary<string, Type> SymmetricDictionary = new Dictionary<string, Type>();
        private static readonly Dictionary<string, Type> HashDictionary = new Dictionary<string, Type>();


        static CryptographyBase()
        {
            foreach (FieldInfo field in typeof(SymmetricProviderEnum).GetFields())
            {
                Type type = (Type) field.GetValue(null);
                SymmetricDictionary.Add(GetClassGuid(type), type);
            }
            foreach (FieldInfo field in typeof(HashProviderEnum).GetFields())
            {
                Type type = (Type) field.GetValue(null);
                HashDictionary.Add(GetClassGuid(type), type);
            }
        }


        private static string GetClassGuid(Type type)
        {
            return type.GUID.ToString(PatternEnum.GuidDigits);
        }

        public static string GenerateSymmetricKey(
            string algorithm = SymmetricAlgorithmEnum.Aes,
            int keySize = AesKeySizeEnum.Length128)
        {
            if (SymmetricDictionary.ContainsKey(algorithm) == false)
            {
                return string.Empty;
            }

            using (SymmetricAlgorithm provider =
                (SymmetricAlgorithm) Activator.CreateInstance(SymmetricDictionary[algorithm]))
            {
                provider.KeySize = keySize;
                provider.GenerateKey();

                return Convert.ToBase64String(provider.Key);
            }
        }

        public static string EncryptSymmetric(
            string key,
            string plainText,
            string algorithm = SymmetricAlgorithmEnum.Aes,
            CipherMode cipherMode = CipherMode.ECB,
            PaddingMode paddingMode = PaddingMode.PKCS7,
            Encoding encoding = null)
        {
            if (SymmetricDictionary.ContainsKey(algorithm) == false)
            {
                return string.Empty;
            }

            if (encoding == null)
            {
                encoding = DefaultEncoding;
            }

            using (SymmetricAlgorithm provider =
                (SymmetricAlgorithm) Activator.CreateInstance(SymmetricDictionary[algorithm]))
            {
                provider.Key = Convert.FromBase64String(key);
                provider.Mode = cipherMode;
                provider.Padding = paddingMode;

                byte[] bytes = encoding.GetBytes(plainText);
                return Convert.ToBase64String(provider
                    .CreateEncryptor()
                    .TransformFinalBlock(bytes, 0, bytes.Length));
            }
        }

        public static string DecryptSymmetric(
            string key,
            string cipherText,
            string algorithm = SymmetricAlgorithmEnum.Aes,
            CipherMode cipherMode = CipherMode.ECB,
            PaddingMode paddingMode = PaddingMode.PKCS7,
            Encoding encoding = null)
        {
            if (SymmetricDictionary.ContainsKey(algorithm) == false)
            {
                return string.Empty;
            }

            if (encoding == null)
            {
                encoding = DefaultEncoding;
            }

            using (SymmetricAlgorithm provider =
                (SymmetricAlgorithm) Activator.CreateInstance(SymmetricDictionary[algorithm]))
            {
                provider.Key = Convert.FromBase64String(key);
                provider.Mode = cipherMode;
                provider.Padding = paddingMode;

                byte[] bytes = Convert.FromBase64String(cipherText);
                return encoding.GetString(provider
                    .CreateDecryptor()
                    .TransformFinalBlock(bytes, 0, bytes.Length));
            }
        }


        public static string Hash(
            string plainText,
            string salt = "",
            string algorithm = HashAlgorithmEnum.SHA256)
        {
            if (HashDictionary.ContainsKey(algorithm) == false)
            {
                return string.Empty;
            }

            using (HashAlgorithm provider = (HashAlgorithm) Activator.CreateInstance(HashDictionary[algorithm]))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainText + salt);
                bytes = provider.ComputeHash(bytes);
                return bytes.Aggregate(string.Empty, (current, x) => current + $"{x:x2}");
            }
        }


        public static string Sign(string key, string data)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            byte[] keyByte = encoding.GetBytes(key);

            HMACSHA256 hmacsha256 = new HMACSHA256(keyByte);
            byte[] messageBytes = encoding.GetBytes(data);
            return Convert.ToBase64String(hmacsha256.ComputeHash(messageBytes));
        }


        /*
         *  Function: ReadPublicKey()
         *  Key Type: PEM
         *  Description: Read public key
         */
        public static AsymmetricKeyParameter ReadPublicKey(string publicKey)
        {
            using (TextReader privateKeyTextReader = new StringReader(publicKey))
            {
                object pemObject = new PemReader(privateKeyTextReader).ReadObject();

                if (pemObject is AsymmetricCipherKeyPair keyPair)
                {
                    return (RsaPrivateCrtKeyParameters)keyPair.Public;
                }

                if (pemObject is RsaPrivateCrtKeyParameters directKey)
                {
                    return directKey;
                }

                return null;
            }
        }


        /*
         *  Function: ReadPrivateKey()
         *  Key Type: PEM
         *  Description: Read private key
         */
        public static AsymmetricKeyParameter ReadPrivateKey(string privateKey)
        {
            using (TextReader privateKeyTextReader = new StringReader(privateKey))
            {
                object pemObject = new PemReader(privateKeyTextReader).ReadObject();

                if (pemObject is AsymmetricCipherKeyPair keyPair)
                {
                    return (RsaPrivateCrtKeyParameters)keyPair.Private;
                }

                if (pemObject is RsaPrivateCrtKeyParameters directKey)
                {
                    return directKey;
                }

                return null;
            }
        }


        /*
         *  Function: GenerateSignature()
         *  Key Type: PEM
         *  Description: Generate signature by using data, private key and hash algorithm
         */
        public static string GenerateSignature(string data, string privateKey, string algorithm)
        {
            byte[] dataByte = Encoding.UTF8.GetBytes(data);
            ISigner signer = SignerUtilities.GetSigner(algorithm);
            signer.Init(true, ReadPrivateKey(privateKey));
            signer.BlockUpdate(dataByte, 0, dataByte.Length);
            byte[] inArray = signer.GenerateSignature();
            return Convert.ToBase64String(inArray);
        }


        public static string GenerateSignature(string data, string privateKey)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(privateKey);
            byte[] inputData = Encoding.UTF8.GetBytes(data);
            HashAlgorithm hash = new SHA1CryptoServiceProvider();

            byte[] signData = rsa.SignData(inputData, hash);
            return Convert.ToBase64String(signData);
        }


        /*
         *  Function: VerifySignature()
         *  Key Type: PEM
         *  Description: Verify signature by using data, signature, public key and hash algorithm
         */
        public static bool VerifySignature(string data, string signature, string publicKey, string algorithm)
        {
            byte[] dataByte = Encoding.UTF8.GetBytes(data);
            ISigner signer = SignerUtilities.GetSigner(algorithm);
            signer.Init(false, ReadPublicKey(publicKey));
            signer.BlockUpdate(dataByte, 0, dataByte.Length);
            return signer.VerifySignature(Convert.FromBase64String(signature));
        }


        /*
         *  Function: EncryptByPrivateKey()
         *  Key Type: PEM
         *  Description: Encrypt data by private key, corresponding to function DecryptByPublicKey()
         *  Note: Not be used at current
         */
        public static string EncryptByPrivateKey(string plainText, string privateKey)
        {
            byte[] plainByte = Encoding.UTF8.GetBytes(plainText);
            Pkcs1Encoding encoding = new Pkcs1Encoding(new RsaEngine());
            encoding.Init(true, ReadPrivateKey(privateKey));

            int blockSize = encoding.GetInputBlockSize();
            List<byte> output = new List<byte>();
            for (int chunkPosition = 0; chunkPosition < plainByte.Length; chunkPosition += blockSize)
            {
                int chunkSize = Math.Min(blockSize, plainByte.Length - chunkPosition);
                output.AddRange(encoding.ProcessBlock(plainByte, chunkPosition, chunkSize));
            }
            return Convert.ToBase64String(output.ToArray());
        }


        /*
         *  Function: EncryptByPrivateKey()
         *  Key Type: PEM
         *  Description: Encrypt data by private key, corresponding to function EncryptByPublicKey()
         *  Note: Not be used at current
         */
        public static string DecryptByPublicKey(string encryptedText, string publicKey)
        {
            byte[] plainByte = Convert.FromBase64String(encryptedText);
            Pkcs1Encoding encoding = new Pkcs1Encoding(new RsaEngine());
            encoding.Init(false, ReadPublicKey(publicKey));

            int blockSize = encoding.GetInputBlockSize();
            List<byte> output = new List<byte>();
            for (int chunkPosition = 0; chunkPosition < plainByte.Length; chunkPosition += blockSize)
            {
                int chunkSize = Math.Min(blockSize, plainByte.Length - chunkPosition);
                output.AddRange(encoding.ProcessBlock(plainByte, chunkPosition, chunkSize));
            }
            return Encoding.UTF8.GetString(output.ToArray());
        }
    }
}