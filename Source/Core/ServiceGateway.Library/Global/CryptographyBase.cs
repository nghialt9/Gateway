using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Bcpg.OpenPgp;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Library.Global
{
    using System.IO;

    using Org.BouncyCastle.Crypto;
    using Org.BouncyCastle.Crypto.Encodings;
    using Org.BouncyCastle.Crypto.Engines;
    using Org.BouncyCastle.Crypto.Parameters;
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
                RsaPrivateCrtKeyParameters privateKeyParams = null;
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
                RsaPrivateCrtKeyParameters privateKeyParams = null;
                if (pemObject is AsymmetricCipherKeyPair keyPair)
                {
                    return (RsaPrivateCrtKeyParameters) keyPair.Private;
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


        /**
        * A simple routine that opens a key ring file and loads the first available key suitable for
        * encryption.
        *
        * @param in
        * @return
        * @m_out
        * @
        */
        public static PgpPublicKey PgpReadPublicKey(Stream inputStream)
        {
            inputStream = PgpUtilities.GetDecoderStream(inputStream);
            PgpPublicKeyRingBundle pgpPub = new PgpPublicKeyRingBundle(inputStream);
            //
            // we just loop through the collection till we find a key suitable for encryption, in the real
            // world you would probably want to be a bit smarter about this.
            //
            //
            // iterate through the key rings.
            //
            foreach (PgpPublicKeyRing kRing in pgpPub.GetKeyRings())
            {
                foreach (PgpPublicKey k in kRing.GetPublicKeys())
                {
                    if (k.IsEncryptionKey)
                        return k;
                }
            }

            throw new ArgumentException("Can't find encryption key in key ring.");
        }

        /**
        * Search a secret key ring collection for a secret key corresponding to
        * keyId if it exists.
        *
        * @param pgpSec a secret key ring collection.
        * @param keyId keyId we want.
        * @param pass passphrase to decrypt secret key with.
        * @return
        */
        private static PgpPrivateKey PgpFindSecretKey(PgpSecretKeyRingBundle pgpSec, long keyId, char[] pass)
        {
            PgpSecretKey pgpSecKey = pgpSec.GetSecretKey(keyId);
            if (pgpSecKey == null)
                return null;

            return pgpSecKey.ExtractPrivateKey(pass);
        }

        /**
        * Decrypt the byte array passed into inputData and return it as
        * another byte array.
        *
        * @param inputData - the data to decrypt
        * @param keyIn - a stream from your private keyring file
        * @param passCode - the password
        * @return - decrypted data as byte array
        */
        public static bool PgpDecrypt(byte[] inputData, Stream keyIn, string passCode, out byte[] res, out string dec)
        {
            dec = string.Empty;
            res = null;
            Stream inputStream = new MemoryStream(inputData);
            inputStream = PgpUtilities.GetDecoderStream(inputStream);
            MemoryStream decoded = new MemoryStream();

            try
            {
                PgpObjectFactory pgpF = new PgpObjectFactory(inputStream);
                PgpEncryptedDataList enc;
                PgpObject o = pgpF.NextPgpObject();

                //
                // the first object might be a Pgp marker packet.
                //
                if (o is PgpEncryptedDataList)
                    enc = (PgpEncryptedDataList)o;
                else
                    enc = (PgpEncryptedDataList)pgpF.NextPgpObject();

                //
                // find the secret key
                //
                PgpPrivateKey sKey = null;
                PgpPublicKeyEncryptedData pbe = null;
                PgpSecretKeyRingBundle pgpSec = new PgpSecretKeyRingBundle(
                PgpUtilities.GetDecoderStream(keyIn));
                foreach (PgpPublicKeyEncryptedData pked in enc.GetEncryptedDataObjects())
                {
                    sKey = PgpFindSecretKey(pgpSec, pked.KeyId, passCode.ToCharArray());
                    if (sKey != null)
                    {
                        pbe = pked;
                        break;
                    }
                }

                if (sKey == null)
                {
                    dec = "secret key for message not found.";
                    return false;
                }

                Stream clear = pbe.GetDataStream(sKey);
                PgpObjectFactory plainFact = new PgpObjectFactory(clear);
                PgpObject message = plainFact.NextPgpObject();

                if (message is PgpCompressedData cData)
                {
                    pgpF = new PgpObjectFactory(cData.GetDataStream());
                    message = pgpF.NextPgpObject();
                }

                if (message is PgpOnePassSignatureList)
                {
                    message = pgpF.NextPgpObject();
                }

                if (message is PgpLiteralData ld)
                {
                    Stream unc = ld.GetInputStream();
                    PipeAll(unc, decoded);

                    res = decoded.ToArray();

                    return true;
                }

                if (message is PgpOnePassSignatureList)
                {
                    dec = "encrypted message contains a signed message - not literal data.";
                    return false;
                }

                dec = "message is not a simple encrypted file - type unknown.";
                return false;
            }
            catch (Exception ex)
            {
                dec = ex.Message + "_" + ex.InnerException?.Message;
                return false;
            }
        }

        /**
        * Encrypt the data.
        *
        * @param inputData - byte array to encrypt
        * @param passPhrase - the password returned by "ReadPublicKey"
        * @param withIntegrityCheck - check the data for errors
        * @param armor - protect the data streams
        * @return - encrypted byte array
        */
        public static byte[] PgpEncrypt(byte[] inputData, PgpPublicKey passPhrase, bool withIntegrityCheck, bool armor)
        {
            byte[] processedData = Compress(inputData, PgpLiteralData.Console, CompressionAlgorithmTag.Uncompressed);

            MemoryStream bOut = new MemoryStream();
            Stream output = bOut;

            if (armor)
                output = new ArmoredOutputStream(output);

            PgpEncryptedDataGenerator encGen = new PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag.Cast5, withIntegrityCheck, new SecureRandom());
            encGen.AddMethod(passPhrase);

            Stream encOut = encGen.Open(output, processedData.Length);

            encOut.Write(processedData, 0, processedData.Length);
            encOut.Close();

            if (armor)
                output.Close();

            return bOut.ToArray();
        }

        public static bool PgpEncrypt(byte[] inputData, byte[] publicKey, out byte[] bOut)
        {
            Stream publicKeyStream = new MemoryStream(publicKey);

            PgpPublicKey encKey = PgpReadPublicKey(publicKeyStream);

            bOut = PgpEncrypt(inputData, encKey, true, true);

            if (bOut == null || bOut.Length <= 0)
            {
                return false;
            }

            return true;
        }

        private static byte[] Compress(byte[] clearData, string fileName, CompressionAlgorithmTag algorithm)
        {
            MemoryStream bOut = new MemoryStream();

            PgpCompressedDataGenerator comData = new PgpCompressedDataGenerator(algorithm);
            Stream cos = comData.Open(bOut); // open it with the final destination
            PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();

            // we want to Generate compressed data. This might be a user option later,
            // in which case we would pass in bOut.
            Stream pOut = lData.Open(
            cos,                    // the compressed output stream
            PgpLiteralData.Binary,
            fileName,               // "filename" to store
            clearData.Length,       // length of clear data
            DateTime.UtcNow         // current time
            );

            pOut.Write(clearData, 0, clearData.Length);
            pOut.Close();

            comData.Close();

            return bOut.ToArray();
        }

        private const int BufferSize = 512;

        public static void PipeAll(Stream inStr, Stream outStr)
        {
            byte[] bs = new byte[BufferSize];
            int numRead;
            while ((numRead = inStr.Read(bs, 0, bs.Length)) > 0)
            {
                outStr.Write(bs, 0, numRead);
            }
        }

        /// <summary>
        /// Generate Sig with Rsa key
        /// </summary>
        /// <param name="data"></param>
        /// <param name="privateKey"></param>
        /// <returns></returns>
        public static string GenerateSignatureBit(string data, string privateKey)
        {
            RSACryptoServiceProvider rsa = PrivateKeyFromPemFile(privateKey);
            byte[] inputData = Encoding.UTF8.GetBytes(data);

            byte[] signData = rsa.SignData(inputData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            return BitConverter.ToString(signData).Replace("-", "").ToLower();
        }

        public static bool VerifySignatureBit(string data, string signature, string publicKey)
        {
            try
            {
                RSACryptoServiceProvider rsa = PublicKeyFromPemFile(publicKey);
                byte[] inputData = Encoding.UTF8.GetBytes(data);

                return rsa.VerifyData(inputData, StringToByteArray(signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch
            {
                return false;
            }
        }

        private static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                .Where(x => x % 2 == 0)
                .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                .ToArray();
        }

        public static RSACryptoServiceProvider PrivateKeyFromPemFile(string filePath)
        {
            //using (TextReader privateKeyTextReader = new StringReader(File.ReadAllText(filePath)))
            using (TextReader privateKeyTextReader = new StringReader(filePath))
            {
                AsymmetricCipherKeyPair readKeyPair = (AsymmetricCipherKeyPair)new PemReader(privateKeyTextReader).ReadObject();

                RsaPrivateCrtKeyParameters privateKeyParams = ((RsaPrivateCrtKeyParameters)readKeyPair.Private);
                RSACryptoServiceProvider cryptoServiceProvider = new RSACryptoServiceProvider(2048);
                RSAParameters parms = new RSAParameters();

                parms.Modulus = privateKeyParams.Modulus.ToByteArrayUnsigned();
                parms.P = privateKeyParams.P.ToByteArrayUnsigned();
                parms.Q = privateKeyParams.Q.ToByteArrayUnsigned();
                parms.DP = privateKeyParams.DP.ToByteArrayUnsigned();
                parms.DQ = privateKeyParams.DQ.ToByteArrayUnsigned();
                parms.InverseQ = privateKeyParams.QInv.ToByteArrayUnsigned();
                parms.D = privateKeyParams.Exponent.ToByteArrayUnsigned();
                parms.Exponent = privateKeyParams.PublicExponent.ToByteArrayUnsigned();

                cryptoServiceProvider.ImportParameters(parms);

                return cryptoServiceProvider;
            }
        }

        public static RSACryptoServiceProvider PublicKeyFromPemFile(string filePath)
        {
            //using (TextReader publicKeyTextReader = new StringReader(File.ReadAllText(filePath)))
            using (TextReader publicKeyTextReader = new StringReader(filePath))
            {
                RsaKeyParameters publicKeyParam = (RsaKeyParameters)new PemReader(publicKeyTextReader).ReadObject();

                RSACryptoServiceProvider cryptoServiceProvider = new RSACryptoServiceProvider(2048);
                RSAParameters parms = new RSAParameters();

                parms.Modulus = publicKeyParam.Modulus.ToByteArrayUnsigned();
                parms.Exponent = publicKeyParam.Exponent.ToByteArrayUnsigned();

                cryptoServiceProvider.ImportParameters(parms);

                return cryptoServiceProvider;
            }
        }

        public static void ExportPrivateKey(RSACryptoServiceProvider csp, TextWriter outputStream)
        {
            if (csp.PublicOnly) throw new ArgumentException("CSP does not contain a private key", "csp");
            RSAParameters parameters = csp.ExportParameters(true);
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryWriter writer = new BinaryWriter(stream);
                writer.Write((byte)0x30); // SEQUENCE
                using (MemoryStream innerStream = new MemoryStream())
                {
                    BinaryWriter innerWriter = new BinaryWriter(innerStream);
                    EncodeIntegerBigEndian(innerWriter, new byte[] { 0x00 }); // Version
                    EncodeIntegerBigEndian(innerWriter, parameters.Modulus);
                    EncodeIntegerBigEndian(innerWriter, parameters.Exponent);
                    EncodeIntegerBigEndian(innerWriter, parameters.D);
                    EncodeIntegerBigEndian(innerWriter, parameters.P);
                    EncodeIntegerBigEndian(innerWriter, parameters.Q);
                    EncodeIntegerBigEndian(innerWriter, parameters.DP);
                    EncodeIntegerBigEndian(innerWriter, parameters.DQ);
                    EncodeIntegerBigEndian(innerWriter, parameters.InverseQ);
                    int length = (int)innerStream.Length;
                    EncodeLength(writer, length);
                    writer.Write(innerStream.GetBuffer(), 0, length);
                }

                char[] base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray();
                outputStream.WriteLine("-----BEGIN RSA PRIVATE KEY-----");
                // Output as Base64 with lines chopped at 64 characters
                for (int i = 0; i < base64.Length; i += 64)
                {
                    outputStream.WriteLine(base64, i, Math.Min(64, base64.Length - i));
                }
                outputStream.WriteLine("-----END RSA PRIVATE KEY-----");
            }
        }

        public static void ExportPublicKey(RSACryptoServiceProvider csp, TextWriter outputStream)
        {
            RSAParameters parameters = csp.ExportParameters(false);
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryWriter writer = new BinaryWriter(stream);
                writer.Write((byte)0x30); // SEQUENCE
                using (MemoryStream innerStream = new MemoryStream())
                {
                    BinaryWriter innerWriter = new BinaryWriter(innerStream);
                    innerWriter.Write((byte)0x30); // SEQUENCE
                    EncodeLength(innerWriter, 13);
                    innerWriter.Write((byte)0x06); // OBJECT IDENTIFIER
                    var rsaEncryptionOid = new byte[] { 0x2a, 0x86, 0x48, 0x86, 0xf7, 0x0d, 0x01, 0x01, 0x01 };
                    EncodeLength(innerWriter, rsaEncryptionOid.Length);
                    innerWriter.Write(rsaEncryptionOid);
                    innerWriter.Write((byte)0x05); // NULL
                    EncodeLength(innerWriter, 0);
                    innerWriter.Write((byte)0x03); // BIT STRING
                    using (MemoryStream bitStringStream = new MemoryStream())
                    {
                        BinaryWriter bitStringWriter = new BinaryWriter(bitStringStream);
                        bitStringWriter.Write((byte)0x00); // # of unused bits
                        bitStringWriter.Write((byte)0x30); // SEQUENCE
                        using (MemoryStream paramsStream = new MemoryStream())
                        {
                            BinaryWriter paramsWriter = new BinaryWriter(paramsStream);
                            EncodeIntegerBigEndian(paramsWriter, parameters.Modulus); // Modulus
                            EncodeIntegerBigEndian(paramsWriter, parameters.Exponent); // Exponent
                            int paramsLength = (int)paramsStream.Length;
                            EncodeLength(bitStringWriter, paramsLength);
                            bitStringWriter.Write(paramsStream.GetBuffer(), 0, paramsLength);
                        }
                        int bitStringLength = (int)bitStringStream.Length;
                        EncodeLength(innerWriter, bitStringLength);
                        innerWriter.Write(bitStringStream.GetBuffer(), 0, bitStringLength);
                    }
                    int length = (int)innerStream.Length;
                    EncodeLength(writer, length);
                    writer.Write(innerStream.GetBuffer(), 0, length);
                }

                char[] base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray();
                outputStream.WriteLine("-----BEGIN PUBLIC KEY-----");
                for (int i = 0; i < base64.Length; i += 64)
                {
                    outputStream.WriteLine(base64, i, Math.Min(64, base64.Length - i));
                }
                outputStream.WriteLine("-----END PUBLIC KEY-----");
            }
        }

        private static void EncodeLength(BinaryWriter stream, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException("length", "Length must be non-negative");
            if (length < 0x80)
            {
                // Short form
                stream.Write((byte)length);
            }
            else
            {
                // Long form
                int temp = length;
                int bytesRequired = 0;
                while (temp > 0)
                {
                    temp >>= 8;
                    bytesRequired++;
                }
                stream.Write((byte)(bytesRequired | 0x80));
                for (int i = bytesRequired - 1; i >= 0; i--)
                {
                    stream.Write((byte)(length >> (8 * i) & 0xff));
                }
            }
        }

        private static void EncodeIntegerBigEndian(BinaryWriter stream, byte[] value, bool forceUnsigned = true)
        {
            stream.Write((byte)0x02); // INTEGER
            int prefixZeros = 0;
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] != 0) break;
                prefixZeros++;
            }
            if (value.Length - prefixZeros == 0)
            {
                EncodeLength(stream, 1);
                stream.Write((byte)0);
            }
            else
            {
                if (forceUnsigned && value[prefixZeros] > 0x7f)
                {
                    // Add a prefix zero to force unsigned if the MSB is 1
                    EncodeLength(stream, value.Length - prefixZeros + 1);
                    stream.Write((byte)0);
                }
                else
                {
                    EncodeLength(stream, value.Length - prefixZeros);
                }
                for (int i = prefixZeros; i < value.Length; i++)
                {
                    stream.Write(value[i]);
                }
            }
        }
    }
}