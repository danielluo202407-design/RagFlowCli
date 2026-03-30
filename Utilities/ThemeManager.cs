namespace RagFlowCli.Utilities;

/// <summary>
/// 输出主题类型
/// </summary>
public enum OutputTheme
{
    /// <summary>
    /// 默认主题（白色文字）
    /// </summary>
    Default,
    
    /// <summary>
    /// 暗色主题
    /// </summary>
    Dark,
    
    /// <summary>
    /// 亮色主题
    /// </summary>
    Light,
    
    /// <summary>
    /// 极简主题（无颜色）
    /// </summary>
    Minimal
}

/// <summary>
/// 输出主题管理器 - 管理控制台输出颜色主题
/// </summary>
public static class ThemeManager
{
    private static OutputTheme _currentTheme = OutputTheme.Default;
    
    /// <summary>
    /// 当前主题
    /// </summary>
    public static OutputTheme CurrentTheme
    {
        get => _currentTheme;
        set
        {
            _currentTheme = value;
            ApplyTheme(value);
        }
    }
    
    /// <summary>
    /// 应用主题
    /// </summary>
    private static void ApplyTheme(OutputTheme theme)
    {
        switch (theme)
        {
            case OutputTheme.Dark:
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.White;
                break;
            case OutputTheme.Light:
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
                break;
            case OutputTheme.Minimal:
                Console.ResetColor();
                break;
            default:
                Console.ResetColor();
                break;
        }
    }
    
    /// <summary>
    /// 获取成功图标
    /// </summary>
    public static string GetSuccessIcon()
    {
        return CurrentTheme == OutputTheme.Minimal ? "[OK]" : "✅";
    }
    
    /// <summary>
    /// 获取警告图标
    /// </summary>
    public static string GetWarningIcon()
    {
        return CurrentTheme == OutputTheme.Minimal ? "[WARN]" : "⚠️";
    }
    
    /// <summary>
    /// 获取错误图标
    /// </summary>
    public static string GetErrorIcon()
    {
        return CurrentTheme == OutputTheme.Minimal ? "[ERROR]" : "❌";
    }
    
    /// <summary>
    /// 获取信息图标
    /// </summary>
    public static string GetInfoIcon()
    {
        return CurrentTheme == OutputTheme.Minimal ? "[INFO]" : "ℹ️";
    }
    
    /// <summary>
    /// 写入带主题颜色的消息
    /// </summary>
    public static void WriteThemed(string message, ThemeColor color)
    {
        var consoleColor = color switch
        {
            ThemeColor.Success => ConsoleColor.Green,
            ThemeColor.Warning => ConsoleColor.Yellow,
            ThemeColor.Error => ConsoleColor.Red,
            ThemeColor.Info => ConsoleColor.Cyan,
            ThemeColor.Debug => ConsoleColor.Gray,
            _ => ConsoleColor.White
        };
        
        if (CurrentTheme == OutputTheme.Minimal)
        {
            Console.WriteLine(message);
        }
        else
        {
            Console.ForegroundColor = consoleColor;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}

/// <summary>
/// 主题颜色枚举
/// </summary>
public enum ThemeColor
{
    /// <summary>
    /// 成功（绿色）
    /// </summary>
    Success,
    
    /// <summary>
    /// 警告（黄色）
    /// </summary>
    Warning,
    
    /// <summary>
    /// 错误（红色）
    /// </summary>
    Error,
    
    /// <summary>
    /// 信息（青色）
    /// </summary>
    Info,
    
    /// <summary>
    /// 调试（灰色）
    /// </summary>
    Debug
}
