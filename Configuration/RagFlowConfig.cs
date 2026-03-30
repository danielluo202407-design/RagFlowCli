using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RagFlowCli;

/// <summary>
/// RAGFlow 配置类 - 管理 API 连接和默认参数设置
/// 支持从环境变量、配置文件和命令行参数加载配置
/// </summary>
public class RagFlowConfig
{
    /// <summary>
    /// RAGFlow API 基础 URL
    /// 默认值：https://ragflow.getac.com
    /// 可通过环境变量 RAGFLOW_BASE_URL 覆盖
    /// </summary>
    public string BaseUrl { get; set; } = "https://ragflow.getac.com";
    
    /// <summary>
    /// RAGFlow API 密钥
    /// 必须设置，可通过以下方式：
    /// 1. 环境变量 RAGFLOW_API_KEY
    /// 2. 配置文件
    /// 3. 命令行参数 --api-key
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;
    
    /// <summary>
    /// 搜索操作默认的数据集 ID 列表
    /// 设置后可在搜索时自动使用这些数据集
    /// </summary>
    public List<string>? DefaultDatasetIds { get; set; }
    
    /// <summary>
    /// 搜索操作默认返回的结果数量
    /// 必须大于 0
    /// </summary>
    public int? DefaultTopK { get; set; }
    
    /// <summary>
    /// 聊天助手默认 ID
    /// 设置后可在聊天命令中省略 --chat-id 参数
    /// </summary>
    public string? DefaultChatId { get; set; }
    
    /// <summary>
    /// Agent 默认 ID
    /// 设置后可在 Agent 命令中省略 --agent-id 参数
    /// </summary>
    public string? DefaultAgentId { get; set; }
    
    /// <summary>
    /// LLM 模型默认名称
    /// 例如："qwen-plus", "gpt-4" 等
    /// </summary>
    public string? DefaultModel { get; set; }

    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <summary>
    /// 从环境变量加载配置
    /// 优先级：环境变量 > 默认值
    /// </summary>
    /// <returns>配置实例</returns>
    public static RagFlowConfig FromEnvironment()
    {
        var config = new RagFlowConfig();
        
        var baseUrl = Environment.GetEnvironmentVariable("RAGFLOW_BASE_URL");
        if (!string.IsNullOrEmpty(baseUrl))
        {
            config.BaseUrl = baseUrl;
        }

        var apiKey = Environment.GetEnvironmentVariable("RAGFLOW_API_KEY");
        if (!string.IsNullOrEmpty(apiKey))
        {
            config.ApiKey = apiKey;
        }

        return config;
    }

    /// <summary>
    /// 获取配置目录路径
    /// 根据操作系统返回不同的配置目录：
    /// - Windows: %APPDATA%\RagFlowCli
    /// - Linux: ~/.config/RagFlowCli
    /// - macOS: ~/Library/Application Support/RagFlowCli
    /// </summary>
    /// <returns>配置目录的完整路径</returns>
    public static string GetConfigDirectory()
    {
        var appName = "RagFlowCli";
        return RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), appName)
            : RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config", appName)
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", appName);
    }

    /// <summary>
    /// 获取配置文件路径
    /// </summary>
    /// <returns>config.json 的完整路径</returns>
    public static string GetConfigFilePath()
    {
        return Path.Combine(GetConfigDirectory(), "config.json");
    }

    /// <summary>
    /// 从配置文件加载配置
    /// 如果配置文件不存在或加载失败，回退到环境变量配置
    /// </summary>
    /// <returns>配置实例</returns>
    /// <remarks>
    /// 配置文件为 JSON 格式，示例：
    /// {
    ///   "baseUrl": "https://ragflow.example.com",
    ///   "apiKey": "your-api-key",
    ///   "defaultDatasetIds": ["dataset-1", "dataset-2"],
    ///   "defaultTopK": 10
    /// }
    /// </remarks>
    public static RagFlowConfig LoadFromFile()
    {
        var configPath = GetConfigFilePath();
        
        if (!File.Exists(configPath))
        {
            return FromEnvironment();
        }

        try
        {
            var json = File.ReadAllText(configPath);
            var config = JsonSerializer.Deserialize<RagFlowConfig>(json, JsonOptions);
            
            // 从环境变量覆盖（环境变量优先级更高）
            var envConfig = FromEnvironment();
            if (!string.IsNullOrEmpty(envConfig.BaseUrl))
            {
                config!.BaseUrl = envConfig.BaseUrl;
            }
            if (!string.IsNullOrEmpty(envConfig.ApiKey))
            {
                config!.ApiKey = envConfig.ApiKey;
            }
            
            return config ?? FromEnvironment();
        }
        catch (Exception ex)
        {
            // 记录警告但不中断流程
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠️  配置文件加载失败：{ex.Message}，使用环境变量配置");
            Console.ResetColor();
            return FromEnvironment();
        }
    }

    /// <summary>
    /// 保存配置到文件
    /// 如果配置目录不存在会自动创建
    /// </summary>
    /// <remarks>
    /// 配置文件会覆盖现有文件，请谨慎操作
    /// 敏感信息（如 API Key）建议加密存储
    /// </remarks>
    public void SaveToFile()
    {
        var configPath = GetConfigFilePath();
        var directory = Path.GetDirectoryName(configPath);
        
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(this, JsonOptions);
        File.WriteAllText(configPath, json);
    }

    /// <summary>
    /// 验证配置的有效性
    /// 检查所有必填字段和格式要求
    /// </summary>
    /// <exception cref="InvalidOperationException">当配置无效时抛出</exception>
    /// <remarks>
    /// 验证项目：
    /// 1. API Key 不能为空
    /// 2. Base URL 必须是有效的 HTTP/HTTPS URL
    /// 3. Dataset IDs 不能包含空字符串
    /// 4. Top-K 必须大于 0
    /// </remarks>
    public void Validate()
    {
        // API Key 验证
        if (string.IsNullOrEmpty(ApiKey))
        {
            throw new InvalidOperationException(
                "API Key is required. Set RAGFLOW_API_KEY environment variable or use --api-key option.");
        }

        // Base URL 验证
        if (string.IsNullOrEmpty(BaseUrl))
        {
            throw new InvalidOperationException("Base URL is required. Set RAGFLOW_BASE_URL environment variable or use --base-url option.");
        }

        if (!Uri.IsWellFormedUriString(BaseUrl, UriKind.Absolute))
        {
            throw new InvalidOperationException(
                $"Invalid Base URL format: {BaseUrl}. Must be a valid HTTP/HTTPS URL (e.g., https://ragflow.example.com)");
        }

        if (!BaseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && 
            !BaseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Base URL must start with http:// or https://");
        }

        // 搜索默认值验证
        if (DefaultDatasetIds != null && DefaultDatasetIds.Count > 0)
        {
            foreach (var id in DefaultDatasetIds)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new InvalidOperationException("Dataset IDs cannot be empty strings.");
                }
            }
        }

        // Top-K 验证
        if (DefaultTopK.HasValue && DefaultTopK <= 0)
        {
            throw new InvalidOperationException($"Top-K must be greater than 0, got {DefaultTopK}.");
        }
    }
}
