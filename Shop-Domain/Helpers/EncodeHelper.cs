using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;

namespace Shop_Domain.Helpers;

public static class PasswordHelper
{
    private const string notificationEncryptKey = "l7f547l216ef40h1a6e2b51dke85023n";
    public static string EncodePasswordMd5(this string password) //Encrypt using MD5    
    {
        byte[] originalBytes;
        byte[] encodedBytes;
        MD5 md5;
        //Instantiate MD5CryptoServiceProvider, get bytes for original password and compute hash (encoded password)    
        md5 = new MD5CryptoServiceProvider();
        originalBytes = Encoding.Default.GetBytes(password);
        encodedBytes = md5.ComputeHash(originalBytes);
        //Convert encoded bytes back to a 'readable' string    
        return BitConverter.ToString(encodedBytes);
    }

    /// <summary>
    /// Encrypt String By Key
    /// </summary>
    /// <param name="key">32 char</param>
    public static string EncryptString(this string plainText, string key)
    {
        byte[] iv = new byte[16];
        byte[] array;

        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = iv;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
                    {
                        streamWriter.Write(plainText);
                    }

                    array = memoryStream.ToArray();
                }
            }
        }

        return Convert.ToBase64String(array);
    }

    /// <summary>
    /// Decrypt String By Key
    /// </summary>
    /// <param name="key">32 char</param>
    public static string DecryptString(this string cipherText, string key)
    {
        byte[] iv = new byte[16];
        byte[] buffer = Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = iv;
            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using (MemoryStream memoryStream = new MemoryStream(buffer))
            {
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader streamReader = new StreamReader(cryptoStream))
                    {
                        return streamReader.ReadToEnd();
                    }
                }
            }
        }
    }

    public static string GenerateNotificationEncryptedSecretKeyCookie(this HttpContext httpContext)
    {
        string str = DateTimeOffset.Now + "|||" + Guid.NewGuid().ToString("N");
        string encrypted = str.EncryptString(notificationEncryptKey);

        if (!httpContext.Request.Cookies.Any(c => c.Key == "notifkey"))
        {
            httpContext.Response.Cookies.Append("notifkey", encrypted);
        }
        return str.Split("|||")[1];
    }
    public static string GetDecryptNotificationCookieSecretKey(this HttpContext httpContext)
    {
        if (httpContext.Request.Cookies.Any(c => c.Key == "notifkey"))
        {
            return DecryptString(httpContext.Request.Cookies["notifkey"], notificationEncryptKey).Split("|||")[1];
        }

        return httpContext.GenerateNotificationEncryptedSecretKeyCookie();
    }
}

