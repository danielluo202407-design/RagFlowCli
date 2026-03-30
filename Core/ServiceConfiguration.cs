using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RagFlowCli.Infrastructure;
using RagFlowCli.Services;

namespace RagFlowCli.Core;

/// <summary>
/// 服务配置 - 配置依赖注入容器
/// </summary>
public static class ServiceConfiguration
{
    public static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();
        
        // 配置管理
        var config = RagFlowConfig.LoadFromFile();
        services.AddSingleton(config);
        
        // 核心服务
        services.AddSingleton<IRagFlowService>(provider =>
        {
            var ragFlowConfig = provider.GetRequiredService<RagFlowConfig>();
            return new RagFlowService(ragFlowConfig.BaseUrl, ragFlowConfig.ApiKey);
        });
        
        // 基础设施
        services.AddSingleton<IHttpService, HttpService>();
        services.AddSingleton<ICacheService, MemoryCacheService>();
        
        // 日志
        services.AddSingleton<ILogger, ConsoleLogger>();
        services.AddLogging(builder =>
        {
            builder.AddConsole();
        });
        
        return services.BuildServiceProvider();
    }
}
