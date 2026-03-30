# 性能基准测试

已添加 BenchmarkDotNet 包，可以按以下方式创建基准测试：

1. 创建独立的基准测试项目:
```bash
dotnet new console -n RagFlowCli.Benchmarks
cd RagFlowCli.Benchmarks
dotnet add reference ../RagFlowCli.csproj
dotnet add package BenchmarkDotNet
```

2. 创建基准测试类:
```csharp
[Benchmark]
public async Task<List<Dataset>> ListDatasets()
{
    var service = new RagFlowService("https://test.com", "test-key");
    return await service.ListDatasetsAsync();
}
```

3. 运行基准测试:
```bash
dotnet run -c Release -- --filter '*'
```

**当前状态**: 包已添加，基准测试框架就绪 ✅

