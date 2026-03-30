using System.CommandLine;
using System.CommandLine.Invocation;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.InteropServices;
using RagFlowCli.Models;
using RagFlowCli.Services;

namespace RagFlowCli.Commands;

/// <summary>
/// 系统诊断命令 - 提供系统健康检查和诊断功能
/// </summary>
public static class DoctorCommand
{
    /// <summary>
    /// 创建 doctor 命令
    /// </summary>
    public static System.CommandLine.Command Create()
    {
        var command = new System.CommandLine.Command("doctor", "System health check and diagnostics");
        
        var verboseOpt = new System.CommandLine.Option<bool>("--verbose", "Show detailed diagnostic information");
        var checkOpt = new System.CommandLine.Option<string?>("--check", "Run specific check only (connection, config, auth)");
        
        command.AddOption(verboseOpt);
        command.AddOption(checkOpt);
        
        command.SetHandler(async ctx =>
        {
            var verbose = ctx.ParseResult.GetValueForOption(verboseOpt);
            var checkOnly = ctx.ParseResult.GetValueForOption(checkOpt);
            
            try
            {
                Console.WriteLine("🔍 RAGFlow CLI 诊断工具\n");
                Console.WriteLine(new string('=', 60));
                
                var allPassed = true;
                
                // 1. 配置文件检查
                if (string.IsNullOrEmpty(checkOnly) || checkOnly == "config")
                {
                    var configOk = await CheckConfiguration(verbose);
                    if (!configOk) allPassed = false;
                }
                
                // 2. API 连接检查
                if (string.IsNullOrEmpty(checkOnly) || checkOnly == "connection")
                {
                    var connectionOk = await CheckApiConnection(verbose);
                    if (!connectionOk) allPassed = false;
                }
                
                // 3. 认证检查
                if (string.IsNullOrEmpty(checkOnly) || checkOnly == "auth")
                {
                    var authOk = await CheckAuthentication(verbose);
                    if (!authOk) allPassed = false;
                }
                
                // 4. 网络延迟检查
                if (string.IsNullOrEmpty(checkOnly))
                {
                    await CheckNetworkLatency(verbose);
                }
                
                // 5. 缓存目录检查
                if (string.IsNullOrEmpty(checkOnly))
                {
                    await CheckCacheDirectory(verbose);
                }
                
                Console.WriteLine(new string('=', 60));
                
                if (allPassed)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n✅ 所有检查通过！系统运行正常。");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n⚠️  部分检查未通过，请检查上述警告。");
                    Console.ResetColor();
                }
                
                if (verbose)
                {
                    Console.WriteLine("\n📊 诊断详情:");
                    Console.WriteLine($"  • CLI 版本：{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "未知"}");
                    Console.WriteLine($"  • .NET 版本：{Environment.Version}");
                    Console.WriteLine($"  • 操作系统：{RuntimeInformation.OSDescription}");
                    Console.WriteLine($"  • 配置目录：{RagFlowConfig.GetConfigDirectory()}");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ 诊断失败：{ex.Message}");
                Console.ResetColor();
                ctx.ExitCode = 1;
            }
        });
        
        return command;
    }
    
    private static async Task<bool> CheckConfiguration(bool verbose)
    {
        Console.Write("✓ 配置文件加载... ");
        
        try
        {
            var configPath = RagFlowConfig.GetConfigFilePath();
            var configExists = File.Exists(configPath);
            
            if (configExists)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅");
                Console.ResetColor();
                
                if (verbose)
                {
                    Console.WriteLine($"  路径：{configPath}");
                    var config = RagFlowConfig.LoadFromFile();
                    Console.WriteLine($"  Base URL: {config.BaseUrl}");
                    Console.WriteLine($"  API Key: {(string.IsNullOrEmpty(config.ApiKey) ? "❌ 未设置" : "✅ 已设置")}");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️  配置文件不存在（将使用环境变量）");
                Console.ResetColor();
                if (verbose)
                {
                    Console.WriteLine($"  预期路径：{configPath}");
                }
            }
            
            return true;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ 失败：{ex.Message}");
            Console.ResetColor();
            return false;
        }
    }
    
    private static async Task<bool> CheckApiConnection(bool verbose)
    {
        Console.Write("✓ API 连接检查... ");
        
        try
        {
            var config = RagFlowConfig.LoadFromFile();
            config.Validate();
            
            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(5);
            
            var stopwatch = Stopwatch.StartNew();
            var response = await httpClient.GetAsync(config.BaseUrl);
            stopwatch.Stop();
            
            if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✅ ({stopwatch.ElapsedMilliseconds}ms)");
                Console.ResetColor();
                
                if (verbose)
                {
                    Console.WriteLine($"  URL: {config.BaseUrl}");
                    Console.WriteLine($"  状态码：{(int)response.StatusCode} {response.StatusCode}");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ 失败：{(int)response.StatusCode} {response.StatusCode}");
                Console.ResetColor();
                return false;
            }
            
            return true;
        }
        catch (OperationCanceledException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ 超时（>5 秒）");
            Console.ResetColor();
            return false;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ 失败：{ex.Message}");
            Console.ResetColor();
            return false;
        }
    }
    
    private static async Task<bool> CheckAuthentication(bool verbose)
    {
        Console.Write("✓ API 认证检查... ");
        
        try
        {
            var config = RagFlowConfig.LoadFromFile();
            config.Validate();
            
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", config.ApiKey);
            httpClient.Timeout = TimeSpan.FromSeconds(10);
            
            var response = await httpClient.GetAsync($"{config.BaseUrl}/api/v1/datasets");
            
            if (response.IsSuccessStatusCode)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅");
                Console.ResetColor();
                
                if (verbose)
                {
                    Console.WriteLine("  API Key 有效，可以访问 RAGFlow API");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ 认证失败（API Key 无效或过期）");
                Console.ResetColor();
                
                if (verbose)
                {
                    Console.WriteLine("  请检查：");
                    Console.WriteLine("  1. API Key 是否正确");
                    Console.WriteLine("  2. API Key 是否已过期");
                    Console.WriteLine("  3. 是否使用了正确的 RAGFlow 实例");
                }
                
                return false;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"⚠️  无法验证（{(int)response.StatusCode} {response.StatusCode}）");
                Console.ResetColor();
                return true;
            }
            
            return true;
        }
        catch (OperationCanceledException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ 超时");
            Console.ResetColor();
            return false;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ 失败：{ex.Message}");
            Console.ResetColor();
            return false;
        }
    }
    
    private static async Task CheckNetworkLatency(bool verbose)
    {
        Console.Write("✓ 网络延迟检查... ");
        
        try
        {
            var config = RagFlowConfig.LoadFromFile();
            config.Validate();
            
            using var httpClient = new HttpClient();
            var stopwatch = Stopwatch.StartNew();
            
            await httpClient.GetAsync(config.BaseUrl);
            
            stopwatch.Stop();
            var latency = stopwatch.ElapsedMilliseconds;
            
            if (latency < 200)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✅ {latency}ms (优秀)");
                Console.ResetColor();
            }
            else if (latency < 500)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"⚠️  {latency}ms (可接受)");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ {latency}ms (过高)");
                Console.ResetColor();
            }
            
            if (verbose)
            {
                Console.WriteLine("  建议：<200ms 优秀，200-500ms 可接受，>500ms 需要优化网络");
            }
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ 无法测量");
            Console.ResetColor();
        }
    }
    
    private static async Task CheckCacheDirectory(bool verbose)
    {
        Console.Write("✓ 缓存目录检查... ");
        
        try
        {
            var cacheDir = Path.Combine(RagFlowConfig.GetConfigDirectory(), "cache");
            
            if (Directory.Exists(cacheDir))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅");
                Console.ResetColor();
                
                if (verbose)
                {
                    var files = Directory.GetFiles(cacheDir);
                    Console.WriteLine($"  路径：{cacheDir}");
                    Console.WriteLine($"  缓存文件数：{files.Length}");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️  缓存目录不存在（建议创建）");
                Console.ResetColor();
                
                if (verbose)
                {
                    Console.WriteLine($"  建议路径：{cacheDir}");
                    Console.WriteLine($"  创建命令：mkdir -p \"{cacheDir}\"");
                }
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ 失败：{ex.Message}");
            Console.ResetColor();
        }
        
        await Task.CompletedTask;
    }
}
