using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using RagFlowCli.Services;

namespace RagFlowCli.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RPlotExporter]
public class DatasetBenchmarks
{
    private RagFlowService? _service;
    private readonly string _baseUrl = "https://ragflow.getac.com";
    private readonly string _apiKey = Environment.GetEnvironmentVariable("RAGFLOW_API_KEY") ?? "";

    [GlobalSetup]
    public void Setup()
    {
        _service = new RagFlowService(_baseUrl, _apiKey);
    }

    [Benchmark]
    public async Task<List<RagFlowCli.Models.Dataset>> ListDatasets()
    {
        if (_service == null) throw new InvalidOperationException("Service not initialized");
        return await _service.ListDatasetsAsync();
    }

    [Benchmark]
    public async Task<RagFlowCli.Models.Dataset> CreateDataset()
    {
        if (_service == null) throw new InvalidOperationException("Service not initialized");
        var name = $"Benchmark_{Guid.NewGuid():N}";
        return await _service.CreateDatasetAsync(name, "Benchmark dataset");
    }
}
