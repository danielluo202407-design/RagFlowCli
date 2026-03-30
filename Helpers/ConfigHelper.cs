namespace RagFlowCli.Helpers;

/// <summary>
/// 配置助手 - 提供配置显示和辅助方法
/// </summary>
public static class ConfigHelper
{
    /// <summary>
    /// 显示配置信息
    /// </summary>
    /// <param name="cfg">配置对象</param>
    /// <param name="showHeader">是否显示标题</param>
    public static void ShowConfiguration(RagFlowConfig cfg, bool showHeader = true)
    {
        if (showHeader)
        {
            Console.WriteLine("📋 当前配置信息:");
            Console.WriteLine(new string('=', 50));
        }

        Console.WriteLine($"  Base URL: {cfg.BaseUrl}");
        Console.WriteLine($"  API Key: {(string.IsNullOrEmpty(cfg.ApiKey) ? "(未设置)" : "✓ (已设置)")}");
        Console.WriteLine();

        Console.WriteLine("搜索默认值:");
        Console.WriteLine(new string('-', 50));
        if (cfg.DefaultDatasetIds != null && cfg.DefaultDatasetIds.Count > 0)
        {
            Console.WriteLine($"  Default Dataset IDs: {string.Join(", ", cfg.DefaultDatasetIds)}");
        }
        else
        {
            Console.WriteLine("  Default Dataset IDs: (未设置)");
        }
        Console.WriteLine($"  Default Top-K: {cfg.DefaultTopK?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "(未设置)"}");
        Console.WriteLine();

        if (!string.IsNullOrEmpty(cfg.DefaultChatId))
        {
            Console.WriteLine($"Chat 默认值:");
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"  Default Chat ID: {cfg.DefaultChatId}");
            Console.WriteLine();
        }

        if (!string.IsNullOrEmpty(cfg.DefaultAgentId))
        {
            Console.WriteLine("Agent 默认值:");
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"  Default Agent ID: {cfg.DefaultAgentId}");
            if (!string.IsNullOrEmpty(cfg.DefaultModel))
            {
                Console.WriteLine($"  Default Model: {cfg.DefaultModel}");
            }
            Console.WriteLine();
        }
    }
}
