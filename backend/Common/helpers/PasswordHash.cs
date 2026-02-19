using System;
using System.Security.Cryptography;
using System.Text;

namespace task_manager_api.Common.helpers;

public static class PasswordHash
{
    public static string Hash(this string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));

        StringBuilder builder = new();
        for (int i = 0; i < bytes.Length; i++)
        {
            builder.Append(bytes[i].ToString("x2"));
        }
        return builder.ToString();
    }
}
