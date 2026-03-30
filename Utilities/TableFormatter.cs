namespace RagFlowCli.Utilities;

/// <summary>
/// 表格格式化工具 - 提供控制台表格输出和格式化工具方法
/// </summary>
public static class TableFormatter
{
    /// <summary>
    /// 计算字符串的显示宽度（中文字符占 2 个位置，其他字符占 1 个位置）
    /// </summary>
    private static int GetDisplayWidth(string text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;
        
        int width = 0;
        foreach (var c in text)
        {
            // CJK 统一汉字范围：U+4E00 - U+9FFF
            // CJK 扩展 A：U+3400 - U+4DBF
            // 中文标点符号等：U+3000 - U+303F
            // 全角字符：U+FF00 - U+FFEF
            if (c >= 0x4E00 && c <= 0x9FFF ||  // CJK 统一汉字
                c >= 0x3400 && c <= 0x4DBF ||  // CJK 扩展 A
                c >= 0x3000 && c <= 0x303F ||  // 中文标点
                c >= 0xFF00 && c <= 0xFFEF)    // 全角字符
            {
                width += 2;
            }
            else
            {
                width += 1;
            }
        }
        return width;
    }
    
    /// <summary>
    /// 按显示宽度截断字符串（保留中文字符完整性）
    /// </summary>
    private static string TruncateByDisplayWidth(string text, int maxDisplayWidth)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        
        int currentWidth = 0;
        int charIndex = 0;
        
        foreach (var c in text)
        {
            int charWidth = (c >= 0x4E00 && c <= 0x9FFF || 
                            c >= 0x3400 && c <= 0x4DBF || 
                            c >= 0x3000 && c <= 0x303F || 
                            c >= 0xFF00 && c <= 0xFFEF) ? 2 : 1;
            
            if (currentWidth + charWidth > maxDisplayWidth)
                break;
            
            currentWidth += charWidth;
            charIndex++;
        }
        
        if (charIndex >= text.Length)
            return text;
        
        return text.Substring(0, charIndex) + "...";
    }
    
    /// <summary>
    /// 按显示宽度填充字符串（用于表格对齐）
    /// </summary>
    private static string PadRightByDisplayWidth(string text, int targetDisplayWidth)
    {
        int currentWidth = GetDisplayWidth(text);
        int paddingNeeded = targetDisplayWidth - currentWidth;
        
        if (paddingNeeded <= 0)
            return text;
        
        return text + new string(' ', paddingNeeded);
    }

    public static string FormatTable<T>(List<T> items, Func<T, string[]> rowFormatter, string[] headers)
    {
        if (items.Count == 0)
        {
            return "No items found.";
        }

        // 计算每列的最大显示宽度（考虑中文字符占 2 个位置）
        int[] columnWidths = new int[headers.Length];
        for (int i = 0; i < headers.Length; i++)
        {
            columnWidths[i] = GetDisplayWidth(headers[i]);
        }

        // 计算每行数据的显示宽度
        var rows = new List<string[]>();
        foreach (var item in items)
        {
            var row = rowFormatter(item);
            rows.Add(row);
            for (int i = 0; i < row.Length && i < columnWidths.Length; i++)
            {
                columnWidths[i] = Math.Max(columnWidths[i], GetDisplayWidth(row[i]));
            }
        }

        // 构建表格
        var sb = new System.Text.StringBuilder();
        
        // 顶边
        sb.AppendLine(BuildBorder(columnWidths, '┌', '┬', '┐'));
        
        // 表头
        sb.AppendLine(BuildRow(headers, columnWidths));
        
        // 分隔线
        sb.AppendLine(BuildBorder(columnWidths, '├', '┼', '┤'));
        
        // 数据行
        foreach (var row in rows)
        {
            sb.AppendLine(BuildRow(row, columnWidths));
        }
        
        // 底边
        sb.AppendLine(BuildBorder(columnWidths, '└', '┴', '┘'));
        
        return sb.ToString();
    }

    private static string BuildBorder(int[] columnWidths, char left, char middle, char right)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(left);
        for (int i = 0; i < columnWidths.Length; i++)
        {
            if (i > 0) sb.Append(middle);
            sb.Append(new string('─', columnWidths[i] + 2));
        }
        sb.Append(right);
        return sb.ToString();
    }

    private static string BuildRow(string[] cells, int[] columnWidths)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append('│');
        for (int i = 0; i < cells.Length && i < columnWidths.Length; i++)
        {
            sb.Append(' ');
            // 使用显示宽度填充，确保中文对齐正确
            sb.Append(PadRightByDisplayWidth(cells[i], columnWidths[i]));
            sb.Append(" │");
        }
        return sb.ToString();
    }

    public static string FormatKeyValue(List<(string Key, string Value)> pairs, string title = "")
    {
        var sb = new System.Text.StringBuilder();
        
        if (!string.IsNullOrEmpty(title))
        {
            sb.AppendLine(title);
            sb.AppendLine(new string('-', 60));
        }
        
        // 使用显示宽度计算最大键长度
        int maxKeyDisplayWidth = pairs.Max(p => GetDisplayWidth(p.Key));
        
        foreach (var (key, value) in pairs)
        {
            // 使用显示宽度填充键
            sb.AppendLine($"{PadRightByDisplayWidth(key, maxKeyDisplayWidth)}: {value}");
        }
        
        return sb.ToString();
    }

    /// <summary>
    /// 按显示宽度截断字符串（考虑中文字符占 2 个位置）
    /// </summary>
    public static string Truncate(string text, int maxDisplayWidth)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        
        int currentWidth = GetDisplayWidth(text);
        if (currentWidth <= maxDisplayWidth)
            return text;
        
        // 需要截断，保留 "...", 所以实际可用宽度是 maxDisplayWidth - 3
        return TruncateByDisplayWidth(text, maxDisplayWidth - 3) + "...";
    }

    public static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        
        return $"{len:0.##} {sizes[order]}";
    }

    public static string FormatDateTime(long? timestamp)
    {
        if (!timestamp.HasValue)
        {
            return "N/A";
        }
        
        try
        {
            var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp.Value).LocalDateTime;
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }
        catch (Exception ex)
        {
            // 记录警告但返回原始值
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠️  时间戳转换失败：{timestamp} ({ex.Message})");
            Console.ResetColor();
            
            // 也记录到日志服务
            ErrorHelper.WriteWarning($"时间戳转换失败：{timestamp} ({ex.Message})");
            
            return timestamp.ToString() ?? "N/A";
        }
    }

    public static string FormatPercentage(double value, int totalDigits = 3)
    {
        return $"{value * 100:N}" + "%";
    }
}
