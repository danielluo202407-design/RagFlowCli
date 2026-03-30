using System.Text.Json;

namespace RagFlowCli.Configuration;

/// <summary>
/// 环境配置管理类 - 支持多环境配置（dev/prod 等）
/// </summary>
public class EnvironmentManager
{
    private static readonly string EnvironmentsDirectory = Path.Combine(RagFlowConfig.GetConfigDirectory(), "environments");
    
    /// <summary>
    /// 当前激活的环境名称
    /// </summary>
    public string CurrentEnvironment { get; private set; } = "default";
    
    /// <summary>
    /// 获取所有可用的环境列表
    /// </summary>
    public static List<string> GetAvailableEnvironments()
    {
        if (!Directory.Exists(EnvironmentsDirectory))
        {
            return new List<string> { "default" };
        }
        
        var files = Directory.GetFiles(EnvironmentsDirectory, "*.json");
        var envs = files.Select(f => Path.GetFileNameWithoutExtension(f)).ToList();
        
        if (!envs.Contains("default"))
        {
            envs.Add("default");
        }
        
        return envs;
    }
    
    /// <summary>
    /// 加载指定环境的配置
    /// </summary>
    /// <param name="environmentName">环境名称</param>
    /// <returns>配置实例</returns>
    public static RagFlowConfig LoadEnvironment(string environmentName = "default")
    {
        var envPath = GetEnvironmentFilePath(environmentName);
        
        if (!File.Exists(envPath))
        {
            if (environmentName == "default")
            {
                return RagFlowConfig.LoadFromFile();
            }
            else
            {
                throw new FileNotFoundException($"环境配置 '{environmentName}' 不存在");
            }
        }
        
        try
        {
            var json = File.ReadAllText(envPath);
            var config = JsonSerializer.Deserialize<RagFlowConfig>(json, RagFlowConfig.JsonOptions);
            return config ?? RagFlowConfig.FromEnvironment();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠️  环境配置加载失败：{ex.Message}");
            Console.ResetColor();
            return RagFlowConfig.FromEnvironment();
        }
    }
    
    /// <summary>
    /// 保存配置到指定环境
    /// </summary>
    /// <param name="config">配置对象</param>
    /// <param name="environmentName">环境名称</param>
    public static void SaveEnvironment(RagFlowConfig config, string environmentName = "default")
    {
        var envPath = GetEnvironmentFilePath(environmentName);
        var directory = Path.GetDirectoryName(envPath);
        
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        var json = JsonSerializer.Serialize(config, RagFlowConfig.JsonOptions);
        File.WriteAllText(envPath, json);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ 环境配置已保存到：{envPath}");
        Console.ResetColor();
    }
    
    /// <summary>
    /// 切换当前环境
    /// </summary>
    /// <param name="environmentName">环境名称</param>
    public void SwitchEnvironment(string environmentName)
    {
        var envPath = GetEnvironmentFilePath(environmentName);
        
        if (!File.Exists(envPath) && environmentName != "default")
        {
            throw new FileNotFoundException($"环境 '{environmentName}' 不存在。使用 'ragflow config env list' 查看可用环境");
        }
        
        CurrentEnvironment = environmentName;
        
        // 保存当前环境选择
        var currentEnvPath = Path.Combine(EnvironmentsDirectory, ".current");
        File.WriteAllText(currentEnvPath, environmentName);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ 已切换到环境：{environmentName}");
        Console.ResetColor();
    }
    
    /// <summary>
    /// 获取当前环境配置
    /// </summary>
    public RagFlowConfig GetCurrentConfig()
    {
        return LoadEnvironment(CurrentEnvironment);
    }
    
    private static string GetEnvironmentFilePath(string environmentName)
    {
        if (environmentName == "default")
        {
            return RagFlowConfig.GetConfigFilePath();
        }
        
        return Path.Combine(EnvironmentsDirectory, $"{environmentName}.json");
    }
    
    /// <summary>
    /// 导出环境配置到文件
    /// </summary>
    public static void ExportEnvironment(string environmentName, string outputPath)
    {
        var config = LoadEnvironment(environmentName);
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"✅ 环境 '{environmentName}' 已导出到：{outputPath}");
    }
    
    /// <summary>
    /// 从文件导入环境配置
    /// </summary>
    public static void ImportEnvironment(string environmentName, string inputPath)
    {
        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException($"配置文件不存在：{inputPath}");
        }
        
        var json = File.ReadAllText(inputPath);
        var config = JsonSerializer.Deserialize<RagFlowConfig>(json, RagFlowConfig.JsonOptions);
        
        if (config == null)
        {
            throw new InvalidDataException("配置文件格式无效");
        }
        
        SaveEnvironment(config, environmentName);
        Console.WriteLine($"✅ 环境 '{environmentName}' 已从 {inputPath} 导入");
    }
    
    /// <summary>
    /// 删除环境配置
    /// </summary>
    public static void DeleteEnvironment(string environmentName)
    {
        if (environmentName == "default")
        {
            throw new InvalidOperationException("不能删除 default 环境");
        }
        
        var envPath = GetEnvironmentFilePath(environmentName);
        if (File.Exists(envPath))
        {
            File.Delete(envPath);
            Console.WriteLine($"✅ 环境 '{environmentName}' 已删除");
        }
        else
        {
            Console.WriteLine($"⚠️  环境 '{environmentName}' 不存在");
        }
    }
}
