using BenchmarkDotNet.Running;
using RagFlowCli.Benchmarks;

var summary = BenchmarkRunner.Run<DatasetBenchmarks>();

Console.WriteLine("Benchmarks completed!");
Console.WriteLine($"Results saved to: {summary.ResultsDirectoryPath}");
