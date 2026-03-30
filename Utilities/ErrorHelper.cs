using RagFlowCli.Services;

namespace RagFlowCli.Utilities;

/// <summary>
/// 错误助手 - 提供智能错误提示和日志记录
/// 支持 RagFlowException、HttpRequestException、InvalidOperationException 等错误类型
/// 根据错误代码提供具体的解决方案建议
/// </summary>
public static class ErrorHelper
{
    /// <summary>
    /// 写入智能错误信息
    /// 根据异常类型提供不同的解决方案和建议
    /// </summary>
    /// <param name="ex">异常对象</param>
    /// <param name="context">错误发生的上下文（如命令名称）</param>
    /// <example>
    /// <code>
    /// ErrorHelper.WriteSmartError(ex, "dataset create");
    /// </code>
    /// </example>
    public static void WriteSmartError(Exception ex, string context = "")
    {
        Console.ForegroundColor = ConsoleColor.Red;
        
        if (ex is RagFlowException ragFlowEx)
        {
            WriteRagFlowError(ragFlowEx, context);
        }
        else if (ex is HttpRequestException httpEx)
        {
            WriteHttpError(httpEx, context);
        }
        else if (ex is InvalidOperationException invalidOpEx)
        {
            WriteValidationError(invalidOpEx, context);
        }
        else
        {
            WriteGenericError(ex, context);
        }
        
        Console.ResetColor();
    }

    private static void WriteRagFlowError(RagFlowException ex, string context)
    {
        Console.WriteLine($"❌ 错误：{ex.Message} (代码：{ex.Code})");
        Console.WriteLine();
        
        // 根据错误代码提供解决方案
        switch (ex.Code)
        {
            case 1001:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • 检查资源 ID 是否正确");
                Console.WriteLine("   • 使用 list 命令查看可用资源");
                if (!string.IsNullOrEmpty(context) && context.Contains("chat"))
                {
                    Console.WriteLine("   • 或者设置默认值：RagFlowCli config set --chat-id <id>");
                }
                break;
            
            case 1002:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • 检查 API Key 是否有足够权限");
                Console.WriteLine("   • 联系管理员获取相应权限");
                break;
            
            case 401:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • API Key 可能已过期或无效");
                Console.WriteLine("   • 使用以下命令验证配置：RagFlowCli config show");
                Console.WriteLine("   • 重新设置 API Key: RagFlowCli config set --api-key <your-key>");
                break;
            
            case 403:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • 当前用户无权执行此操作");
                Console.WriteLine("   • 联系管理员检查权限设置");
                break;
            
            case 404:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • 资源不存在或已被删除");
                Console.WriteLine("   • 使用 list 命令查看可用资源列表");
                break;
            
            case 500:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • 服务器内部错误，请稍后重试");
                Console.WriteLine("   • 如果问题持续，联系管理员检查服务器状态");
                break;
            
            default:
                Console.WriteLine("💡 解决方案:");
                Console.WriteLine("   • 检查输入参数是否正确");
                Console.WriteLine("   • 使用 --help 查看命令用法");
                break;
        }
        
        Console.WriteLine();
        Console.WriteLine("📖 使用 RagFlowCli --help 查看更多帮助");
    }

    private static void WriteHttpError(HttpRequestException ex, string context)
    {
        Console.WriteLine($"❌ 网络错误：无法连接到 RAGFlow 服务器");
        Console.WriteLine();
        Console.WriteLine($"   详细信息：{ex.Message}");
        Console.WriteLine();
        Console.WriteLine("💡 解决方案:");
        Console.WriteLine("   • 检查网络连接是否正常");
        Console.WriteLine("   • 验证 Base URL 是否正确：RagFlowCli config show");
        Console.WriteLine("   • 检查服务器是否正在运行");
        Console.WriteLine("   • 如果是 HTTPS，确认证书是否有效");
        Console.WriteLine();
        Console.WriteLine("🔧 使用 --base-url 指定正确的服务器地址");
    }

    private static void WriteValidationError(InvalidOperationException ex, string context)
    {
        Console.WriteLine($"❌ 配置错误：{ex.Message}");
        Console.WriteLine();
        Console.WriteLine("💡 解决方案:");
        
        if (ex.Message.Contains("API Key"))
        {
            Console.WriteLine("   • 设置 API Key: RagFlowCli config set --api-key <your-key>");
            Console.WriteLine("   • 或使用环境变量：export RAGFLOW_API_KEY=<your-key>");
            Console.WriteLine("   • 或在命令中指定：RagFlowCli --api-key <your-key> ...");
        }
        else if (ex.Message.Contains("Base URL"))
        {
            Console.WriteLine("   • 设置 Base URL: RagFlowCli config set --base-url <url>");
            Console.WriteLine("   • 或使用环境变量：export RAGFLOW_BASE_URL=<url>");
        }
        else
        {
            Console.WriteLine("   • 检查配置：RagFlowCli config show");
            Console.WriteLine("   • 使用 --help 查看命令用法");
        }
        
        Console.WriteLine();
        Console.WriteLine("📋 使用 RagFlowCli config show 查看当前配置");
    }

    private static void WriteGenericError(Exception ex, string context)
    {
        Console.WriteLine($"❌ 错误：{ex.Message}");
        Console.WriteLine();
        Console.WriteLine("💡 解决方案:");
        Console.WriteLine("   • 检查输入参数是否正确");
        Console.WriteLine("   • 使用 --help 查看命令用法");
        Console.WriteLine("   • 如果问题持续，使用 --verbose 查看详细日志");
        Console.WriteLine();
        Console.WriteLine($"🔍 错误类型：{ex.GetType().Name}");
    }

    /// <summary>
    /// 写入警告信息
    /// 用于显示非致命性问题的提示
    /// </summary>
    /// <param name="message">警告消息</param>
    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"⚠️  警告：{message}");
        Console.ResetColor();
    }

    /// <summary>
    /// 写入成功信息
    /// 用于显示操作成功的确认
    /// </summary>
    /// <param name="message">成功消息</param>
    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ {message}");
        Console.ResetColor();
    }

    /// <summary>
    /// 写入信息消息
    /// 用于显示一般性信息
    /// </summary>
    /// <param name="message">信息消息</param>
    public static void WriteInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"ℹ️  {message}");
        Console.ResetColor();
    }

    /// <summary>
    /// 写入提示信息
    /// 用于显示操作建议和使用技巧
    /// </summary>
    /// <param name="message">提示消息</param>
    public static void WriteTip(string message)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"💡 提示：{message}");
        Console.ResetColor();
    }
}
