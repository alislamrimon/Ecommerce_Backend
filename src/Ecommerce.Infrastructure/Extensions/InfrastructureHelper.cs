using System.Security.Cryptography;

namespace Ecommerce.Infrastructure.Extensions
{
    public class InfrastructureHelper
    {
        public static string EncryptPassword(string text)
        {
            try
            {
                string key = "";
                string iv = "";
                string result = "";

                using (var aes = Aes.Create())
                {
                    ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(text);
                        }
                        result = Convert.ToBase64String(ms.ToArray());
                    }
                    key = Convert.ToBase64String(aes.Key);
                    iv = Convert.ToBase64String(aes.IV);
                }
                string encryptedText = key + "|" + iv + "|" + result;
                return encryptedText;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
