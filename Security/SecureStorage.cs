using System.Security.Cryptography;
using static System.Security.Cryptography.ProtectedData;
using System.Text;

namespace RagFlowCli.Security;

/// <summary>
/// 安全存储助手 - 提供 API Key 加密存储功能
/// </summary>
public static class SecureStorage
{
    /// <summary>
    /// 加密 API Key
    /// Windows 平台使用 DPAPI，其他平台使用 AES 加密
    /// </summary>
    /// <param name="apiKey">要加密的 API Key</param>
    /// <returns>Base64 编码的加密字符串</returns>
    /// <exception cref="ArgumentException">当 API Key 为空时抛出</exception>
    /// <remarks>
    /// Windows: 使用 DPAPI 保护数据（最安全）
    /// Linux/macOS: 使用 AES-256 加密（生产环境应使用 libsecret/Keychain）
    /// </remarks>
    public static string EncryptApiKey(string apiKey)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new ArgumentException("API Key 不能为空", nameof(apiKey));
        }

        try
        {
            // Windows: 使用 DPAPI
            if (OperatingSystem.IsWindows())
            {
                var plainText = Encoding.UTF8.GetBytes(apiKey);
                var encryptedBytes = ProtectedData.Protect(
                    plainText,
                    null,
                    DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(encryptedBytes);
            }
            // Linux/macOS: 使用简单加密（生产环境应使用 libsecret）
            else
            {
                // 注意：这是简单加密，仅用于演示
                // 生产环境应使用 Keychain/SecretService
                var plainText = Encoding.UTF8.GetBytes(apiKey);
                var key = GetMachineKey();
                
                using var aes = Aes.Create();
                aes.Key = key;
                aes.GenerateIV();
                
                using var encryptor = aes.CreateEncryptor();
                var encryptedBytes = encryptor.TransformFinalBlock(plainText, 0, plainText.Length);
                
                var result = new byte[aes.IV.Length + encryptedBytes.Length];
                Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);
                
                return Convert.ToBase64String(result);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("加密 API Key 失败", ex);
        }
    }

    /// <summary>
    /// 解密 API Key
    /// </summary>
    /// <param name="encryptedApiKey">Base64 编码的加密字符串</param>
    /// <returns>解密后的 API Key 原文</returns>
    /// <exception cref="ArgumentException">当加密字符串为空时抛出</exception>
    /// <exception cref="InvalidOperationException">当解密失败时抛出</exception>
    public static string DecryptApiKey(string encryptedApiKey)
    {
        if (string.IsNullOrEmpty(encryptedApiKey))
        {
            throw new ArgumentException("加密的 API Key 不能为空", nameof(encryptedApiKey));
        }

        try
        {
            var encryptedBytes = Convert.FromBase64String(encryptedApiKey);

            // Windows: 使用 DPAPI
            if (OperatingSystem.IsWindows())
            {
                var plainText = ProtectedData.Unprotect(
                    encryptedBytes,
                    null,
                    DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainText);
            }
            // Linux/macOS: 使用简单解密
            else
            {
                var iv = new byte[16];
                var cipherText = new byte[encryptedBytes.Length - 16];
                
                Buffer.BlockCopy(encryptedBytes, 0, iv, 0, 16);
                Buffer.BlockCopy(encryptedBytes, 16, cipherText, 0, cipherText.Length);
                
                using var aes = Aes.Create();
                aes.Key = GetMachineKey();
                aes.IV = iv;
                
                using var decryptor = aes.CreateDecryptor();
                var plainText = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                
                return Encoding.UTF8.GetString(plainText);
            }
        }
        catch (CryptographicException ex)
        {
            throw new InvalidOperationException("解密 API Key 失败，可能是密钥已损坏或不匹配", ex);
        }
    }

    /// <summary>
    /// 获取机器密钥（用于非 Windows 平台）
    /// </summary>
    /// <summary>
    /// 获取机器密钥（用于非 Windows 平台）
    /// 基于机器名和用户名生成唯一的 AES 密钥
    /// </summary>
    /// <returns>32 字节 SHA256 哈希值</returns>
    private static byte[] GetMachineKey()
    {
        // 使用机器名和用户名生成密钥
        var machineInfo = Environment.MachineName + Environment.UserName;
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(Encoding.UTF8.GetBytes(machineInfo));
    }

    /// <summary>
    /// 保存加密的 API Key 到配置文件
    /// </summary>
    /// <param name="apiKey">要保存的 API Key 原文</param>
    /// <param name="configPath">配置文件路径</param>
    /// <remarks>
    /// 配置文件会标记 IsEncrypted=true 以区分明文配置
    /// </remarks>
    public static void SaveEncryptedApiKey(string apiKey, string configPath)
    {
        var encrypted = EncryptApiKey(apiKey);
        
        var directory = Path.GetDirectoryName(configPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var config = new
        {
            ApiKey = encrypted,
            IsEncrypted = true
        };

        var json = System.Text.Json.JsonSerializer.Serialize(config, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(configPath, json);
    }

    /// <summary>
    /// 从配置文件加载并解密 API Key
    /// </summary>
    /// <param name="configPath">配置文件路径</param>
    /// <returns>解密后的 API Key，如果文件不存在则返回 null</returns>
    public static string? LoadDecryptedApiKey(string configPath)
    {
        if (!File.Exists(configPath))
        {
            return null;
        }

        var json = File.ReadAllText(configPath);
        var config = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(json);

        if (config == null || !config.ContainsKey("ApiKey"))
        {
            return null;
        }

        var encryptedKey = config["ApiKey"].ToString();
        if (string.IsNullOrEmpty(encryptedKey))
        {
            return null;
        }

        // 检查是否加密
        if (config.ContainsKey("IsEncrypted") && config["IsEncrypted"].ToString() == "True")
        {
            return DecryptApiKey(encryptedKey);
        }

        // 未加密，直接返回
        return encryptedKey;
    }
}
