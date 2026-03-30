using System.CommandLine;
using System.CommandLine.Builder;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;
using System.Globalization;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using RagFlowCli.Models;
using RagFlowCli.Services;
using RagFlowCli.Utilities;
using RagFlowCli.Configuration;
using RagFlowCli.Commands;

namespace RagFlowCli;

public class Program
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly Option<string?> BaseUrlOption = new("--base-url", "RAGFlow API Base URL");
    private static readonly Option<string?> ApiKeyOption = new("--api-key", "RAGFlow API Key");

    public static async Task<int> Main(string[] args)
    {
        // 设置控制台输出编码为 UTF-8，确保中文和 Unicode 字符正确显示
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        var rootCommand = new RootCommand("RAGFlow CLI - RAGFlow 命令行工具");
        rootCommand.AddGlobalOption(BaseUrlOption);
        rootCommand.AddGlobalOption(ApiKeyOption);
        
        // 添加主命令
        var datasetCmd = CreateDatasetCommand();
        var documentCmd = CreateDocumentCommand();
        var chunkCmd = CreateChunkCommand();
        var retrievalCmd = CreateRetrievalCommand();
        var chatCmd = CreateChatCommand();
        var agentCmd = CreateAgentCommand();
        var configCmd = CreateConfigCommand();
        var searchCmd = CreateQuickSearchCommand();
        
        rootCommand.AddCommand(datasetCmd);
        rootCommand.AddCommand(documentCmd);
        rootCommand.AddCommand(chunkCmd);
        rootCommand.AddCommand(retrievalCmd);
        rootCommand.AddCommand(chatCmd);
        rootCommand.AddCommand(agentCmd);
        rootCommand.AddCommand(configCmd);
        rootCommand.AddCommand(searchCmd);
        
        // doctor 诊断命令
        var doctorCmd = DoctorCommand.Create();
        rootCommand.AddCommand(doctorCmd);
        
        // 添加命令别名（Aliases）
        // search -> s
        searchCmd.AddAlias("s");
        // chat complete -> c
        var chatCompleteCmd = chatCmd.Subcommands.FirstOrDefault(c => c.Name == "complete");
        chatCompleteCmd?.AddAlias("c");
        // agent complete -> a
        var agentCompleteCmd = agentCmd.Subcommands.FirstOrDefault(c => c.Name == "complete");
        agentCompleteCmd?.AddAlias("a");
        // dataset list -> d l, dataset create -> d c
        var datasetListCmd = datasetCmd.Subcommands.FirstOrDefault(c => c.Name == "list");
        datasetListCmd?.AddAlias("dl");
        var datasetCreateCmd = datasetCmd.Subcommands.FirstOrDefault(c => c.Name == "create");
        datasetCreateCmd?.AddAlias("dc");
        // document list -> doc l
        var documentListCmd = documentCmd.Subcommands.FirstOrDefault(c => c.Name == "list");
        documentListCmd?.AddAlias("docl");
        
        rootCommand.SetHandler(() => Console.WriteLine("RAGFlow CLI - Use --help for available commands\n\n快捷命令:\n  s \"问题\" - 搜索\n  c \"消息\" - Chat 补全\n  a \"消息\" - Agent 补全\n  dl - 数据集列表\n  dc - 创建数据集\n  docl - 文档列表"));
        return await rootCommand.InvokeAsync(args);
    }

    private static RagFlowConfig GetConfig(InvocationContext context)
    {
        // 首先从配置文件加载（包含默认 dataset-ids 和 top-k）
        var config = RagFlowConfig.LoadFromFile();
        
        // 命令行参数覆盖配置文件
        var baseUrl = context.ParseResult.GetValueForOption(BaseUrlOption);
        if (!string.IsNullOrEmpty(baseUrl)) config.BaseUrl = baseUrl;
        var apiKey = context.ParseResult.GetValueForOption(ApiKeyOption);
        if (!string.IsNullOrEmpty(apiKey)) config.ApiKey = apiKey;
        
        config.Validate();
        return config;
    }

    private static void WriteError(string message) => Console.Error.WriteLine(message);
    private static void WriteJson<T>(T data) => Console.WriteLine(JsonSerializer.Serialize(data, JsonOptions));
    
    private static void WriteOutput<T>(T data, string format, Func<T, string> tableFormatter)
    {
        if (format.ToLower() == "json")
        {
            WriteJson(data);
        }
        else
        {
            // 默认表格格式
            Console.WriteLine(tableFormatter(data));
        }
    }
    
    private static void WriteSmartError(Exception ex, string context = "")
    {
        ErrorHelper.WriteSmartError(ex, context);
    }
    
    private static void WriteProgress(int current, int total, string status = "")
    {
        var percentage = (int)((double)current / total * 100);
        var progressBar = new string('█', percentage / 5) + new string('░', 20 - percentage / 5);
        Console.Write($"\r[{progressBar}] {percentage}% ({current}/{total}) {status}");
        if (current >= total) Console.WriteLine();
    }
    
    private static void WriteStatus(string status, string icon = "✓")
    {
        Console.WriteLine($"{icon} {status}");
    }

    private static Command CreateDatasetCommand()
    {
        var command = new Command("dataset", "Dataset management");

        var createCmd = new Command("create", "Create a new dataset");
        var nameOpt = new Option<string>("--name", "Dataset name") { IsRequired = true };
        var descOpt = new Option<string?>("--description", "Dataset description");
        var embedOpt = new Option<string?>("--embedding-model", "Embedding model");
        var permOpt = new Option<string?>("--permission", "Permission: me, team");
        var chunkOpt = new Option<string?>("--chunk-method", "Chunk method");
        createCmd.AddOption(nameOpt); createCmd.AddOption(descOpt); createCmd.AddOption(embedOpt);
        createCmd.AddOption(permOpt); createCmd.AddOption(chunkOpt);
        createCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var ds = await svc.CreateDatasetAsync(ctx.ParseResult.GetValueForOption(nameOpt)!,
                    ctx.ParseResult.GetValueForOption(descOpt), ctx.ParseResult.GetValueForOption(embedOpt),
                    ctx.ParseResult.GetValueForOption(permOpt), ctx.ParseResult.GetValueForOption(chunkOpt));
                WriteJson(ds);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var listCmd = new Command("list", "List datasets");
        var pageOpt = new Option<int>("--page", () => 1, "Page number");
        var pageSizeOpt = new Option<int>("--page-size", () => 30, "Page size");
        var nameFiltOpt = new Option<string?>("--name", "Filter by name");
        var idFiltOpt = new Option<string?>("--id", "Filter by id");
        var orderbyOpt = new Option<string?>("--orderby", "Order by field");
        var formatOpt = new Option<string>("--format", () => "table", "Output format: table, json");
        var interactiveOpt = new Option<bool>("--interactive", "Interactive selection") { IsRequired = false };
        listCmd.AddOption(pageOpt); listCmd.AddOption(pageSizeOpt); listCmd.AddOption(nameFiltOpt);
        listCmd.AddOption(idFiltOpt); listCmd.AddOption(orderbyOpt); listCmd.AddOption(formatOpt);
        listCmd.AddOption(interactiveOpt);
        listCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var format = ctx.ParseResult.GetValueForOption(formatOpt);
                var interactive = ctx.ParseResult.GetValueForOption(interactiveOpt);
                var ds = await svc.ListDatasetsAsync(ctx.ParseResult.GetValueForOption(pageOpt),
                    ctx.ParseResult.GetValueForOption(pageSizeOpt), orderby: ctx.ParseResult.GetValueForOption(orderbyOpt),
                    name: ctx.ParseResult.GetValueForOption(nameFiltOpt), id: ctx.ParseResult.GetValueForOption(idFiltOpt));
                
                if (ds.Count == 0)
                {
                    Console.WriteLine("No datasets found.");
                    return;
                }
                
                if (format.ToLower() == "json")
                {
                    WriteJson(ds);
                }
                else if (interactive)
                {
                    // 交互式选择模式
                    Console.WriteLine("\n可用数据集列表:");
                    Console.WriteLine(new string('-', 70));
                    
                    for (int i = 0; i < ds.Count; i++)
                    {
                        var dataset = ds[i];
                        Console.WriteLine($"  [{i + 1}] {dataset.Name,-30} ID: {dataset.Id}");
                    }
                    
                    Console.WriteLine(new string('-', 70));
                    Console.WriteLine("\n💡 输入序号选择数据集 (输入 'q' 退出):");
                    Console.Write("> ");
                    
                    var input = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(input) || input.Equals("q", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                    
                    if (int.TryParse(input, out var selectedIndex) && selectedIndex >= 1 && selectedIndex <= ds.Count)
                    {
                        var selected = ds[selectedIndex - 1];
                        Console.WriteLine($"\n✅ 已选择：{selected.Name}");
                        Console.WriteLine($"   ID: {selected.Id}");
                        Console.WriteLine($"\n💡 使用此 ID 的命令:");
                        Console.WriteLine($"   RagFlowCli search \"问题\" --dataset-ids \"{selected.Id}\"");
                        Console.WriteLine($"   RagFlowCli document upload --dataset-id \"{selected.Id}\" --files \"...\"");
                    }
                    else
                    {
                        Console.WriteLine("⚠️  无效的选择");
                    }
                }
                else
                {
                    // 表格格式输出
                    Console.WriteLine(TableFormatter.FormatTable(ds, 
                        d => new[] { 
                            TableFormatter.Truncate(d.Name, 30), 
                            d.Id,  // 显示完整 ID，方便用户复制使用
                            d.Avatar ?? "N/A"
                        },
                        new[] { "名称", "ID", "头像" }));
                    
                    Console.WriteLine($"\n共 {ds.Count} 个数据集");
                    Console.WriteLine("\n💡 使用 --interactive 进行交互式选择");
                }
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset list"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset list"); ctx.ExitCode = 1; }
        });

        var delCmd = new Command("delete", "Delete datasets");
        var idsOpt = new Option<string>("--ids", "Dataset IDs (comma separated)") { IsRequired = true };
        delCmd.AddOption(idsOpt);
        delCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var idsStr = ctx.ParseResult.GetValueForOption(idsOpt);
                var ids = idsStr?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>();
                var r = await svc.DeleteDatasetsAsync(ids);
                Console.WriteLine($"Successfully deleted {ids.Count} datasets");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset delete"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset delete"); ctx.ExitCode = 1; }
        });

        var updCmd = new Command("update", "Update a dataset");
        var dsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var uNameOpt = new Option<string?>("--name", "New name");
        var uDescOpt = new Option<string?>("--description", "New description");
        var uEmbedOpt = new Option<string?>("--embedding-model", "New embedding model");
        var uPermOpt = new Option<string?>("--permission", "New permission");
        var uChunkOpt = new Option<string?>("--chunk-method", "New chunk method");
        updCmd.AddOption(dsIdOpt); updCmd.AddOption(uNameOpt); updCmd.AddOption(uDescOpt);
        updCmd.AddOption(uEmbedOpt); updCmd.AddOption(uPermOpt); updCmd.AddOption(uChunkOpt);
        updCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var r = await svc.UpdateDatasetAsync(ctx.ParseResult.GetValueForOption(dsIdOpt)!,
                    ctx.ParseResult.GetValueForOption(uNameOpt), ctx.ParseResult.GetValueForOption(uDescOpt),
                    ctx.ParseResult.GetValueForOption(uEmbedOpt), ctx.ParseResult.GetValueForOption(uPermOpt),
                    ctx.ParseResult.GetValueForOption(uChunkOpt));
                Console.WriteLine("Dataset updated successfully");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var kgCmd = new Command("kg", "Knowledge graph operations");
        var kgGetCmd = new Command("get", "Get knowledge graph");
        var kgDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        kgGetCmd.AddOption(kgDsIdOpt);
        kgGetCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var kg = await svc.GetKnowledgeGraphAsync(ctx.ParseResult.GetValueForOption(kgDsIdOpt)!);
                if (kg != null) WriteJson(kg); else Console.WriteLine("No knowledge graph found");
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var kgDelCmd = new Command("delete", "Delete knowledge graph");
        var kgDelDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        kgDelCmd.AddOption(kgDelDsIdOpt);
        kgDelCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var r = await svc.DeleteKnowledgeGraphAsync(ctx.ParseResult.GetValueForOption(kgDelDsIdOpt)!);
                Console.WriteLine("Knowledge graph deleted successfully");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        kgCmd.AddCommand(kgGetCmd); kgCmd.AddCommand(kgDelCmd);
        command.AddCommand(createCmd); command.AddCommand(listCmd);
        command.AddCommand(delCmd); command.AddCommand(updCmd); command.AddCommand(kgCmd);
        return command;
    }

    private static Command CreateDocumentCommand()
    {
        var command = new Command("document", "Document management");

        var uploadCmd = new Command("upload", "Upload documents");
        var upDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var filesOpt = new Option<List<string>>("--files", "Files to upload") { IsRequired = false };
        var progressOpt = new Option<bool>("--progress", "Show upload progress") { IsRequired = false };
        var interactiveOpt = new Option<bool>("--interactive", "Interactive file selection") { IsRequired = false };
        uploadCmd.AddOption(upDsIdOpt); uploadCmd.AddOption(filesOpt); uploadCmd.AddOption(progressOpt); uploadCmd.AddOption(interactiveOpt);
        uploadCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var files = ctx.ParseResult.GetValueForOption(filesOpt);
                var showProgress = ctx.ParseResult.GetValueForOption(progressOpt);
                var interactive = ctx.ParseResult.GetValueForOption(interactiveOpt);
                
                // 交互式文件选择
                if (interactive || (files == null || files.Count == 0))
                {
                    Console.WriteLine("💡 交互式文件上传模式");
                    Console.WriteLine(new string('-', 50));
                    
                    var selectedFiles = new List<string>();
                    Console.WriteLine("请输入文件路径（每行一个，输入空行结束）:");
                    
                    while (true)
                    {
                        Console.Write($"> 文件 {selectedFiles.Count + 1}: ");
                        var input = Console.ReadLine()?.Trim();
                        if (string.IsNullOrEmpty(input))
                        {
                            if (selectedFiles.Count == 0)
                            {
                                Console.WriteLine("⚠️  至少需要一个文件");
                                continue;
                            }
                            break;
                        }
                        
                        if (File.Exists(input))
                        {
                            selectedFiles.Add(input);
                            Console.WriteLine($"  ✓ 已添加：{Path.GetFileName(input)}");
                        }
                        else
                        {
                            Console.WriteLine($"  ✗ 文件不存在：{input}");
                        }
                    }
                    
                    files = selectedFiles;
                    Console.WriteLine($"\n共选择 {files.Count} 个文件");
                }
                
                if (files == null || files.Count == 0)
                {
                    WriteSmartError(new InvalidOperationException("未指定任何文件"), "document upload");
                    ctx.ExitCode = 1;
                    return;
                }
                
                if (showProgress)
                {
                    Console.WriteLine($"开始上传 {files.Count} 个文件...");
                    WriteProgress(0, files.Count, "准备中...");
                }
                
                var docs = await svc.UploadDocumentsAsync(ctx.ParseResult.GetValueForOption(upDsIdOpt)!, files);
                
                if (showProgress)
                {
                    WriteProgress(docs.Count, files.Count, "上传完成!");
                    Console.WriteLine($"\n✅ 成功上传 {docs.Count} 个文件");
                }
                else
                {
                    Console.WriteLine($"Successfully uploaded {docs.Count} documents");
                }
                WriteJson(docs);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "document upload"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "document upload"); ctx.ExitCode = 1; }
        });

        var listCmd = new Command("list", "List documents");
        var lDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var lPageOpt = new Option<int>("--page", () => 1, "Page number");
        var lPageSizeOpt = new Option<int>("--page-size", () => 30, "Page size");
        var kwOpt = new Option<string?>("--keywords", "Search keywords");
        var sufOpt = new Option<List<string>>("--suffix", "Filter by suffix");
        var runOpt = new Option<List<string>>("--run", "Filter by parse status");
        var lFormatOpt = new Option<string>("--format", () => "table", "Output format: table, json");
        listCmd.AddOption(lDsIdOpt); listCmd.AddOption(lPageOpt); listCmd.AddOption(lPageSizeOpt);
        listCmd.AddOption(kwOpt); listCmd.AddOption(sufOpt); listCmd.AddOption(runOpt);
        listCmd.AddOption(lFormatOpt);
        listCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var format = ctx.ParseResult.GetValueForOption(lFormatOpt);
                var docs = await svc.ListDocumentsAsync(ctx.ParseResult.GetValueForOption(lDsIdOpt)!,
                    ctx.ParseResult.GetValueForOption(lPageOpt), ctx.ParseResult.GetValueForOption(lPageSizeOpt),
                    ctx.ParseResult.GetValueForOption(kwOpt), suffix: ctx.ParseResult.GetValueForOption(sufOpt),
                    run: ctx.ParseResult.GetValueForOption(runOpt));
                
                if (format.ToLower() == "json")
                {
                    WriteJson(docs);
                }
                else
                {
                    Console.WriteLine(TableFormatter.FormatTable(docs,
                        d => new[] {
                            TableFormatter.Truncate(d.Name, 25),
                            d.Id.Length > 12 ? d.Id.Substring(0, 12) + "..." : d.Id,
                            d.Run ?? "N/A",
                            TableFormatter.FormatFileSize(d.Size),
                            TableFormatter.FormatDateTime(d.CreateTime)
                        },
                        new[] { "名称", "ID", "状态", "大小", "创建时间" }));
                    
                    Console.WriteLine($"\n共 {docs.Count} 个文档");
                }
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var delCmd = new Command("delete", "Delete documents");
        var dDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var dIdsOpt = new Option<string>("--ids", "Document IDs (comma separated)") { IsRequired = true };
        var dProgressOpt = new Option<bool>("--progress", "Show deletion progress") { IsRequired = false };
        delCmd.AddOption(dDsIdOpt); delCmd.AddOption(dIdsOpt); delCmd.AddOption(dProgressOpt);
        delCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var idsStr = ctx.ParseResult.GetValueForOption(dIdsOpt);
                var ids = idsStr?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>();
                var showProgress = ctx.ParseResult.GetValueForOption(dProgressOpt);
                
                if (showProgress && ids.Count > 1)
                {
                    Console.WriteLine($"开始删除 {ids.Count} 个文档...");
                    WriteProgress(0, ids.Count, "准备中...");
                }
                
                var r = await svc.DeleteDocumentsAsync(ctx.ParseResult.GetValueForOption(dDsIdOpt)!, ids);
                
                if (showProgress && ids.Count > 1)
                {
                    WriteProgress(ids.Count, ids.Count, "删除完成!");
                    Console.WriteLine($"\n✅ 成功删除 {ids.Count} 个文档");
                }
                else
                {
                    Console.WriteLine($"Successfully deleted {ids.Count} documents");
                }
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "document delete"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "document delete"); ctx.ExitCode = 1; }
        });

        var parseCmd = new Command("parse", "Parse documents");
        var pDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var pDocIdsOpt = new Option<string>("--document-ids", "Document IDs (comma separated)") { IsRequired = true };
        var pProgressOpt = new Option<bool>("--progress", "Show parsing progress") { IsRequired = false };
        parseCmd.AddOption(pDsIdOpt); parseCmd.AddOption(pDocIdsOpt); parseCmd.AddOption(pProgressOpt);
        parseCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var docIdsStr = ctx.ParseResult.GetValueForOption(pDocIdsOpt);
                var docIds = docIdsStr?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>();
                var showProgress = ctx.ParseResult.GetValueForOption(pProgressOpt);
                
                if (showProgress)
                {
                    Console.WriteLine($"开始解析 {docIds.Count} 个文档...");
                    WriteProgress(0, docIds.Count, "准备中...");
                }
                
                var r = await svc.ParseDocumentsAsync(ctx.ParseResult.GetValueForOption(pDsIdOpt)!, docIds);
                
                if (showProgress)
                {
                    WriteProgress(docIds.Count, docIds.Count, "解析完成!");
                    Console.WriteLine($"\n✅ 成功提交 {docIds.Count} 个文档解析");
                }
                else
                {
                    Console.WriteLine("Documents parsing started");
                }
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "document parse"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "document parse"); ctx.ExitCode = 1; }
        });

        var updCmd = new Command("update", "Update a document");
        var uDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var uDocIdOpt = new Option<string>("--document-id", "Document ID") { IsRequired = true };
        var uNameOpt = new Option<string?>("--name", "New document name");
        var uChunkOpt = new Option<string?>("--chunk-method", "New chunk method");
        updCmd.AddOption(uDsIdOpt); updCmd.AddOption(uDocIdOpt); updCmd.AddOption(uNameOpt); updCmd.AddOption(uChunkOpt);
        updCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var r = await svc.UpdateDocumentAsync(
                    ctx.ParseResult.GetValueForOption(uDsIdOpt)!,
                    ctx.ParseResult.GetValueForOption(uDocIdOpt)!,
                    ctx.ParseResult.GetValueForOption(uNameOpt),
                    chunkMethod: ctx.ParseResult.GetValueForOption(uChunkOpt));
                Console.WriteLine("Document updated successfully");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        command.AddCommand(uploadCmd); command.AddCommand(listCmd);
        command.AddCommand(delCmd); command.AddCommand(parseCmd); command.AddCommand(updCmd);
        return command;
    }

    private static Command CreateChunkCommand()
    {
        var command = new Command("chunk", "Chunk management");

        var addCmd = new Command("add", "Add a chunk");
        var aDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var aDocIdOpt = new Option<string>("--document-id", "Document ID") { IsRequired = true };
        var contentOpt = new Option<string>("--content", "Chunk content") { IsRequired = true };
        var aKwOpt = new Option<List<string>>("--keywords", "Important keywords");
        var aQOpt = new Option<List<string>>("--questions", "Questions for this chunk");
        addCmd.AddOption(aDsIdOpt); addCmd.AddOption(aDocIdOpt); addCmd.AddOption(contentOpt);
        addCmd.AddOption(aKwOpt); addCmd.AddOption(aQOpt);
        addCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var chunk = await svc.AddChunkAsync(ctx.ParseResult.GetValueForOption(aDsIdOpt)!,
                    ctx.ParseResult.GetValueForOption(aDocIdOpt)!, ctx.ParseResult.GetValueForOption(contentOpt)!,
                    ctx.ParseResult.GetValueForOption(aKwOpt), ctx.ParseResult.GetValueForOption(aQOpt));
                WriteJson(chunk);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var listCmd = new Command("list", "List chunks");
        var lDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var lDocIdOpt = new Option<string>("--document-id", "Document ID") { IsRequired = true };
        var lPageOpt = new Option<int>("--page", () => 1, "Page number");
        var lPageSizeOpt = new Option<int>("--page-size", () => 30, "Page size");
        var lKwOpt = new Option<string?>("--keywords", "Search keywords");
        listCmd.AddOption(lDsIdOpt); listCmd.AddOption(lDocIdOpt); listCmd.AddOption(lPageOpt);
        listCmd.AddOption(lPageSizeOpt); listCmd.AddOption(lKwOpt);
        listCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var (chunks, doc, total) = await svc.ListChunksAsync(ctx.ParseResult.GetValueForOption(lDsIdOpt)!,
                    ctx.ParseResult.GetValueForOption(lDocIdOpt)!, ctx.ParseResult.GetValueForOption(lKwOpt),
                    ctx.ParseResult.GetValueForOption(lPageOpt), ctx.ParseResult.GetValueForOption(lPageSizeOpt));
                WriteJson(new { Total = total, Document = doc, Chunks = chunks });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var delCmd = new Command("delete", "Delete chunks");
        var dDsIdOpt = new Option<string>("--dataset-id", "Dataset ID") { IsRequired = true };
        var dDocIdOpt = new Option<string>("--document-id", "Document ID") { IsRequired = true };
        var dChunkIdsOpt = new Option<string>("--chunk-ids", "Chunk IDs (comma separated)") { IsRequired = true };
        delCmd.AddOption(dDsIdOpt); delCmd.AddOption(dDocIdOpt); delCmd.AddOption(dChunkIdsOpt);
        delCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var chunkIdsStr = ctx.ParseResult.GetValueForOption(dChunkIdsOpt);
                var chunkIds = chunkIdsStr?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>();
                var r = await svc.DeleteChunksAsync(ctx.ParseResult.GetValueForOption(dDsIdOpt)!,
                    ctx.ParseResult.GetValueForOption(dDocIdOpt)!, chunkIds);
                Console.WriteLine($"Successfully deleted {chunkIds.Count} chunks");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        command.AddCommand(addCmd); command.AddCommand(listCmd); command.AddCommand(delCmd);
        return command;
    }

    private static Command CreateRetrievalCommand()
    {
        var command = new Command("retrieval", "Retrieval operations");

        // 完整版本：ragflow retrieval search --question "问题" --dataset-ids "id1,id2"
        var searchCmd = new Command("search", "Search for chunks");
        var qOpt = new Option<string>("--question", "Search question") { IsRequired = true };
        var sDsIdsOpt = new Option<List<string>>("--dataset-ids", "Dataset IDs to search");
        var sDocIdsOpt = new Option<List<string>>("--document-ids", "Document IDs to search");
        var sPageOpt = new Option<int>("--page", () => 1, "Page number");
        var sPageSizeOpt = new Option<int>("--page-size", () => 30, "Page size");
        var sThreshOpt = new Option<double?>("--similarity-threshold", "Similarity threshold");
        var sVwOpt = new Option<double?>("--vector-weight", "Vector similarity weight");
        var sTopKOpt = new Option<int?>("--top-k", "Top K results");
        var sKwOpt = new Option<bool>("--keyword", "Use keyword search");
        var sHlOpt = new Option<bool>("--highlight", "Enable highlight");
        searchCmd.AddOption(qOpt); searchCmd.AddOption(sDsIdsOpt); searchCmd.AddOption(sDocIdsOpt);
        searchCmd.AddOption(sPageOpt); searchCmd.AddOption(sPageSizeOpt); searchCmd.AddOption(sThreshOpt);
        searchCmd.AddOption(sVwOpt); searchCmd.AddOption(sTopKOpt); searchCmd.AddOption(sKwOpt);
        searchCmd.AddOption(sHlOpt);
        searchCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var result = await svc.RetrieveAsync(ctx.ParseResult.GetValueForOption(qOpt)!,
                    ctx.ParseResult.GetValueForOption(sDsIdsOpt), ctx.ParseResult.GetValueForOption(sDocIdsOpt),
                    ctx.ParseResult.GetValueForOption(sPageOpt), ctx.ParseResult.GetValueForOption(sPageSizeOpt),
                    ctx.ParseResult.GetValueForOption(sThreshOpt), ctx.ParseResult.GetValueForOption(sVwOpt),
                    ctx.ParseResult.GetValueForOption(sTopKOpt), keyword: ctx.ParseResult.GetValueForOption(sKwOpt),
                    highlight: ctx.ParseResult.GetValueForOption(sHlOpt));
                WriteJson(result);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        command.AddCommand(searchCmd);
        return command;
    }

    private static Command CreateChatCommand()
    {
        var command = new Command("chat", "Chat assistant management");

        var createCmd = new Command("create", "Create a new chat assistant");
        var cNameOpt = new Option<string>("--name", "Chat assistant name") { IsRequired = true };
        var cDsIdsOpt = new Option<List<string>>("--dataset-ids", "Dataset IDs") { IsRequired = true };
        var cModelOpt = new Option<string?>("--model", "LLM model name");
        var cTempOpt = new Option<float?>("--temperature", "LLM temperature");
        createCmd.AddOption(cNameOpt); createCmd.AddOption(cDsIdsOpt);
        createCmd.AddOption(cModelOpt); createCmd.AddOption(cTempOpt);
        createCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var model = ctx.ParseResult.GetValueForOption(cModelOpt);
                var temp = ctx.ParseResult.GetValueForOption(cTempOpt);
                ChatLlmConfig? llmConfig = null;
                if (!string.IsNullOrEmpty(model) || temp.HasValue)
                {
                    llmConfig = new ChatLlmConfig { ModelName = model ?? "qwen-plus", Temperature = temp ?? 0.1f };
                }
                var chat = await svc.CreateChatAsync(ctx.ParseResult.GetValueForOption(cNameOpt)!,
                    ctx.ParseResult.GetValueForOption(cDsIdsOpt)!, llm: llmConfig);
                WriteJson(chat);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var listCmd = new Command("list", "List chat assistants");
        var lPageOpt = new Option<int>("--page", () => 1, "Page number");
        var lPageSizeOpt = new Option<int>("--page-size", () => 30, "Page size");
        var lIdOpt = new Option<string?>("--id", "Filter by ID");
        var lNameOpt = new Option<string?>("--name", "Filter by name");
        var lOrderbyOpt = new Option<string?>("--orderby", "Order by field (create_time, update_time)");
        var lDescOpt = new Option<bool?>("--desc", "Sort in descending order");
        var clFormatOpt = new Option<string>("--format", () => "table", "Output format: table, json");
        listCmd.AddOption(lPageOpt); listCmd.AddOption(lPageSizeOpt);
        listCmd.AddOption(lIdOpt); listCmd.AddOption(lNameOpt);
        listCmd.AddOption(lOrderbyOpt); listCmd.AddOption(lDescOpt);
        listCmd.AddOption(clFormatOpt);
        listCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var format = ctx.ParseResult.GetValueForOption(clFormatOpt);
                var chats = await svc.ListChatsAsync(
                    ctx.ParseResult.GetValueForOption(lPageOpt),
                    ctx.ParseResult.GetValueForOption(lPageSizeOpt),
                    id: ctx.ParseResult.GetValueForOption(lIdOpt),
                    name: ctx.ParseResult.GetValueForOption(lNameOpt),
                    orderby: ctx.ParseResult.GetValueForOption(lOrderbyOpt),
                    desc: ctx.ParseResult.GetValueForOption(lDescOpt));
                
                if (chats.Count == 0)
                {
                    Console.WriteLine("No chat assistants found.");
                    return;
                }
                
                if (format.ToLower() == "json")
                {
                    WriteJson(chats);
                }
                else
                {
                    Console.WriteLine($"\nFound {chats.Count} chat assistant(s):");
                    Console.WriteLine(TableFormatter.FormatTable(chats,
                        c => new[] {
                            TableFormatter.Truncate(c.Name, 25),
                            c.Id.Length > 12 ? c.Id.Substring(0, 12) + "..." : c.Id,
                            c.DatasetIds.Count.ToString(),
                            c.Llm?.ModelName ?? "N/A"
                        },
                        new[] { "名称", "ID", "数据集数", "模型" }));
                    
                    Console.WriteLine("\n💡 使用 --format json 查看详细 JSON 数据");
                }
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var completeCmd = new Command("complete", "Chat completion");
        var chatIdOpt = new Option<string?>("--chat-id", "Chat ID");
        var msgOpt = new Option<string>("--message", "User message") { IsRequired = false };
        var streamOpt = new Option<bool>("--stream", "Enable streaming");
        var interactiveOpt = new Option<bool>("--interactive", "Interactive multi-turn conversation") { IsRequired = false };
        completeCmd.AddOption(chatIdOpt); completeCmd.AddOption(msgOpt); completeCmd.AddOption(streamOpt); completeCmd.AddOption(interactiveOpt);
        completeCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                
                // 使用配置文件中的默认 chat-id（如果命令行未指定）
                var chatId = ctx.ParseResult.GetValueForOption(chatIdOpt) ?? cfg.DefaultChatId;
                var interactive = ctx.ParseResult.GetValueForOption(interactiveOpt);
                
                if (string.IsNullOrEmpty(chatId))
                {
                    WriteSmartError(new InvalidOperationException("Chat ID is required"), "chat complete");
                    ctx.ExitCode = 1;
                    return;
                }
                
                // 交互式多轮对话模式
                if (interactive)
                {
                    Console.WriteLine($"💬 交互式对话模式 (Chat ID: {chatId.Substring(0, Math.Min(8, chatId.Length))}...)");
                    Console.WriteLine(new string('-', 50));
                    Console.WriteLine("💡 提示：输入 'quit' 或 'exit' 退出对话，输入 'clear' 清空上下文\n");
                    
                    var conversationHistory = new List<ChatMessage>();
                    
                    while (true)
                    {
                        Console.Write("👤 你：");
                        var userInput = Console.ReadLine()?.Trim();
                        
                        if (string.IsNullOrEmpty(userInput))
                        {
                            continue;
                        }
                        
                        if (userInput.Equals("quit", StringComparison.OrdinalIgnoreCase) || 
                            userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("\n👋 再见！");
                            break;
                        }
                        
                        if (userInput.Equals("clear", StringComparison.OrdinalIgnoreCase))
                        {
                            conversationHistory.Clear();
                            Console.WriteLine("✓ 上下文已清空\n");
                            continue;
                        }
                        
                        // 添加用户消息到历史
                        conversationHistory.Add(new ChatMessage { Role = "user", Content = userInput });
                        
                        // 发送请求
                        Console.Write("🤖 AI: ");
                        try
                        {
                            var aiResponse = await svc.ChatCompletionAsync(chatId, conversationHistory, stream: false);
                            if (!string.IsNullOrEmpty(aiResponse))
                            {
                                Console.WriteLine(aiResponse);
                                // 添加 AI 响应到历史
                                conversationHistory.Add(new ChatMessage { Role = "assistant", Content = aiResponse });
                            }
                            else
                            {
                                Console.WriteLine("⚠️  警告：AI 返回空响应");
                            }
                        }
                        catch (RagFlowException ex)
                        {
                            Console.WriteLine($"\n❌ 错误：{ex.Message}");
                            conversationHistory.RemoveAt(conversationHistory.Count - 1); // 移除失败的用户消息
                        }
                        Console.WriteLine();
                    }
                    return;
                }
                
                // 单次对话模式
                var message = ctx.ParseResult.GetValueForOption(msgOpt);
                if (string.IsNullOrEmpty(message))
                {
                    WriteSmartError(new InvalidOperationException("Message is required (use --message or --interactive)"), "chat complete");
                    ctx.ExitCode = 1;
                    return;
                }
                
                var messages = new List<ChatMessage> { new() { Role = "user", Content = message } };
                var response = await svc.ChatCompletionAsync(chatId,
                    messages, stream: ctx.ParseResult.GetValueForOption(streamOpt));
                if (string.IsNullOrEmpty(response))
                {
                    WriteSmartError(new InvalidOperationException("Empty response from API"), "chat complete");
                    ctx.ExitCode = 1;
                }
                else
                {
                    Console.WriteLine(response);
                }
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "chat complete"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "chat complete"); ctx.ExitCode = 1; }
        });

        var delCmd = new Command("delete", "Delete chat assistants");
        var delIdsOpt = new Option<string>("--ids", "Chat IDs (comma separated)") { IsRequired = true };
        delCmd.AddOption(delIdsOpt);
        delCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var idsStr = ctx.ParseResult.GetValueForOption(delIdsOpt);
                var ids = idsStr?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>();
                var r = await svc.DeleteChatsAsync(ids);
                Console.WriteLine($"Successfully deleted {ids.Count} chat assistants");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var updCmd = new Command("update", "Update a chat assistant");
        var uChatIdOpt = new Option<string>("--chat-id", "Chat ID") { IsRequired = true };
        var uNameOpt = new Option<string?>("--name", "New name");
        var uDsIdsOpt = new Option<List<string>>("--dataset-ids", "New dataset IDs");
        var uModelOpt = new Option<string?>("--model", "New LLM model name");
        var uTempOpt = new Option<float?>("--temperature", "New LLM temperature");
        updCmd.AddOption(uChatIdOpt); updCmd.AddOption(uNameOpt); updCmd.AddOption(uDsIdsOpt);
        updCmd.AddOption(uModelOpt); updCmd.AddOption(uTempOpt);
        updCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var chatId = ctx.ParseResult.GetValueForOption(uChatIdOpt)!;
                var model = ctx.ParseResult.GetValueForOption(uModelOpt);
                var temp = ctx.ParseResult.GetValueForOption(uTempOpt);
                ChatLlmConfig? llmConfig = null;
                if (!string.IsNullOrEmpty(model) || temp.HasValue)
                {
                    llmConfig = new ChatLlmConfig { ModelName = model ?? "qwen-plus", Temperature = temp ?? 0.1f };
                }
                var r = await svc.UpdateChatAsync(chatId,
                    ctx.ParseResult.GetValueForOption(uNameOpt),
                    datasetIds: ctx.ParseResult.GetValueForOption(uDsIdsOpt),
                    llm: llmConfig);
                Console.WriteLine("Chat assistant updated successfully");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        // Session management subcommand
        var sessionCmd = new Command("session", "Session management");
        
        var sessionCreateCmd = new Command("create", "Create a new session");
        var scChatIdOpt = new Option<string>("--chat-id", "Chat ID") { IsRequired = true };
        sessionCreateCmd.AddOption(scChatIdOpt);
        sessionCreateCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var session = await svc.CreateSessionAsync(ctx.ParseResult.GetValueForOption(scChatIdOpt)!);
                Console.WriteLine("Session created successfully");
                WriteJson(session);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var sessionListCmd = new Command("list", "List sessions");
        var slChatIdOpt = new Option<string>("--chat-id", "Chat ID") { IsRequired = true };
        var slPageOpt = new Option<int>("--page", () => 1, "Page number");
        var slPageSizeOpt = new Option<int>("--page-size", () => 30, "Page size");
        var slIdOpt = new Option<string?>("--id", "Filter by ID");
        var slFormatOpt = new Option<string>("--format", () => "table", "Output format: table, json");
        sessionListCmd.AddOption(slChatIdOpt); sessionListCmd.AddOption(slPageOpt); sessionListCmd.AddOption(slPageSizeOpt);
        sessionListCmd.AddOption(slIdOpt); sessionListCmd.AddOption(slFormatOpt);
        sessionListCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var format = ctx.ParseResult.GetValueForOption(slFormatOpt);
                var sessions = await svc.ListSessionsAsync(
                    ctx.ParseResult.GetValueForOption(slChatIdOpt)!,
                    ctx.ParseResult.GetValueForOption(slPageOpt),
                    ctx.ParseResult.GetValueForOption(slPageSizeOpt),
                    id: ctx.ParseResult.GetValueForOption(slIdOpt));
                
                if (sessions.Count == 0)
                {
                    Console.WriteLine("No sessions found.");
                    return;
                }
                
                if (format.ToLower() == "json")
                {
                    WriteJson(sessions);
                }
                else
                {
                    Console.WriteLine($"\nFound {sessions.Count} session(s):");
                    Console.WriteLine(TableFormatter.FormatTable(sessions,
                        s => new[] {
                            TableFormatter.Truncate(s.Name, 25),
                            s.Id.Length > 12 ? s.Id.Substring(0, 12) + "..." : s.Id,
                            TableFormatter.FormatDateTime(s.CreateTime)
                        },
                        new[] { "名称", "ID", "创建时间" }));
                    
                    Console.WriteLine("\n💡 使用 --format json 查看详细 JSON 数据");
                }
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        var sessionDelCmd = new Command("delete", "Delete sessions");
        var sdChatIdOpt = new Option<string>("--chat-id", "Chat ID") { IsRequired = true };
        var sdIdsOpt = new Option<string>("--ids", "Session IDs (comma separated)") { IsRequired = true };
        sessionDelCmd.AddOption(sdChatIdOpt); sessionDelCmd.AddOption(sdIdsOpt);
        sessionDelCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var idsStr = ctx.ParseResult.GetValueForOption(sdIdsOpt);
                var ids = idsStr?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>();
                var r = await svc.DeleteSessionsAsync(ctx.ParseResult.GetValueForOption(sdChatIdOpt)!, ids);
                Console.WriteLine($"Successfully deleted {ids.Count} sessions");
                WriteJson(new { Success = r });
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });

        sessionCmd.AddCommand(sessionCreateCmd);
        sessionCmd.AddCommand(sessionListCmd);
        sessionCmd.AddCommand(sessionDelCmd);

        command.AddCommand(createCmd); command.AddCommand(listCmd); command.AddCommand(completeCmd); command.AddCommand(delCmd); command.AddCommand(updCmd); command.AddCommand(sessionCmd);
        return command;
    }

    /// <summary>
    /// 简化搜索命令：ragflow search "问题" [--top-k 10] [--highlight] [--dataset-ids "..."]
    /// 或 ragflow search --list 列出可用数据集
    /// 使用配置文件中的默认值（如果设置）
    /// </summary>
    private static Command CreateQuickSearchCommand()
    {
        var command = new Command("search", "Quick search (use --dataset-ids or list available datasets)");
        var questionArg = new Argument<string>("question", "Search question") { Arity = ArgumentArity.ZeroOrOne };
        command.AddArgument(questionArg);
        
        var topKOpt = new Option<int?>("--top-k", "Top K results (default: 10 or config value)");
        var hlOpt = new Option<bool>("--highlight", "Enable highlight");
        var dsIdsOpt = new Option<List<string>>("--dataset-ids", "Dataset IDs (comma-separated)");
        var listOpt = new Option<bool>("--list", "List available datasets and exit");
        
        command.AddOption(topKOpt);
        command.AddOption(hlOpt);
        command.AddOption(dsIdsOpt);
        command.AddOption(listOpt);
        
        command.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                var question = ctx.ParseResult.GetValueForArgument(questionArg);
                
                // 如果只是要列出数据集
                if (ctx.ParseResult.GetValueForOption(listOpt) || string.IsNullOrEmpty(question))
                {
                    var datasets = await svc.ListDatasetsAsync();
                    Console.WriteLine("\nAvailable datasets:");
                    Console.WriteLine(new string('-', 70));
                    foreach (var ds in datasets)
                    {
                        Console.WriteLine($"  {ds.Name,-30} ID: {ds.Id}");
                    }
                    if (datasets.Any())
                    {
                        Console.WriteLine($"\nUsage: RagFlowCli search \"问题\" --dataset-ids \"{datasets.First().Id}\"");
                        Console.WriteLine($"       RagFlowCli search \"问题\" --dataset-ids \"id1,id2\" --top-k 10\n");
                    }
                    return;
                }
                
                // 优先使用命令行参数，其次使用配置文件默认值，最后使用硬编码默认值
                var topK = ctx.ParseResult.GetValueForOption(topKOpt) ?? cfg.DefaultTopK ?? 10;
                var highlight = ctx.ParseResult.GetValueForOption(hlOpt);
                var datasetIds = ctx.ParseResult.GetValueForOption(dsIdsOpt);
                
                // 如果命令行没有指定 dataset-ids，尝试使用配置文件中的默认值
                if ((datasetIds == null || datasetIds.Count == 0) && cfg.DefaultDatasetIds != null && cfg.DefaultDatasetIds.Count > 0)
                {
                    datasetIds = cfg.DefaultDatasetIds;
                    Console.WriteLine($"💡 使用配置文件中的默认 Dataset IDs: {string.Join(", ", datasetIds)}");
                }
                
                // 如果仍然没有指定 dataset-ids，提示用户
                if (datasetIds == null || datasetIds.Count == 0)
                {
                    var datasets = await svc.ListDatasetsAsync();
                    Console.WriteLine("\n⚠️  No dataset specified. Available datasets:");
                    Console.WriteLine(new string('-', 70));
                    foreach (var ds in datasets.Take(5))
                    {
                        Console.WriteLine($"  {ds.Name,-30} ID: {ds.Id}");
                    }
                    if (datasets.Count > 5) Console.WriteLine($"  ... and {datasets.Count - 5} more");
                    Console.WriteLine($"\n💡 设置默认 Dataset IDs:");
                    Console.WriteLine($"  RagFlowCli config set --dataset-ids \"{datasets.First().Id}\"");
                    Console.WriteLine($"  RagFlowCli config set --dataset-ids \"id1,id2\" --top-k 10");
                    Console.WriteLine($"\n💡 使用示例:");
                    Console.WriteLine($"  RagFlowCli search \"{question}\" --dataset-ids \"{datasets.First().Id}\"");
                    Console.WriteLine($"  RagFlowCli search \"{question}\" --dataset-ids \"id1,id2\" --top-k 10");
                    Console.WriteLine($"  RagFlowCli search --list\n");
                    return;
                }
                
                var result = await svc.RetrieveAsync(question, datasetIds, null, topK: topK, highlight: highlight);
                WriteJson(result);
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "dataset create"); ctx.ExitCode = 1; }
        });
        
        return command;
    }

    private static Command CreateConfigCommand()
    {
        var command = new Command("config", "Configuration management");
        
        var showCmd = new Command("show", "Show current configuration");
        showCmd.SetHandler(ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                Console.WriteLine("Current Configuration:");
                Console.WriteLine(new string('-', 60));
                Console.WriteLine($"Base URL: {cfg.BaseUrl}");
                Console.WriteLine($"API Key:  {cfg.ApiKey.Substring(0, Math.Min(20, cfg.ApiKey.Length))}...");
                
                // 搜索配置
                Console.WriteLine("\n[Search Defaults]");
                if (cfg.DefaultDatasetIds != null && cfg.DefaultDatasetIds.Count > 0)
                {
                    Console.WriteLine($"  Default Dataset IDs: {string.Join(", ", cfg.DefaultDatasetIds)}");
                }
                else
                {
                    Console.WriteLine($"  Default Dataset IDs: (not set)");
                }
                Console.WriteLine($"  Default Top-K: {cfg.DefaultTopK?.ToString() ?? "(not set)"}");
                
                // Chat 配置
                Console.WriteLine("\n[Chat Defaults]");
                Console.WriteLine($"  Default Chat ID: {cfg.DefaultChatId ?? "(not set)"}");
                
                // Agent 配置
                Console.WriteLine("\n[Agent Defaults]");
                Console.WriteLine($"  Default Agent ID: {cfg.DefaultAgentId ?? "(not set)"}");
                Console.WriteLine($"  Default Model: {cfg.DefaultModel ?? "(not set)"}");
                
                Console.WriteLine($"\nConfig file location: {RagFlowConfig.GetConfigFilePath()}");
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config show");
                ctx.ExitCode = 1;
            }
        });
        
        var setCmd = new Command("set", "Set configuration values");
        var setDatasetIdsOpt = new Option<List<string>>("--dataset-ids", "Default dataset IDs for search (comma-separated)");
        var setTopKOpt = new Option<int?>("--top-k", "Default top-k value for search");
        var setChatIdOpt = new Option<string?>("--chat-id", "Default chat ID for chat complete command");
        var setAgentIdOpt = new Option<string?>("--agent-id", "Default agent ID for agent complete command");
        var setModelOpt = new Option<string?>("--model", "Default model for agent complete command");
        setCmd.AddOption(setDatasetIdsOpt);
        setCmd.AddOption(setTopKOpt);
        setCmd.AddOption(setChatIdOpt);
        setCmd.AddOption(setAgentIdOpt);
        setCmd.AddOption(setModelOpt);
        setCmd.SetHandler(ctx =>
        {
            try
            {
                // 从配置文件加载，而不是从环境变量
                var cfg = RagFlowConfig.LoadFromFile();
                
                var datasetIds = ctx.ParseResult.GetValueForOption(setDatasetIdsOpt);
                var topK = ctx.ParseResult.GetValueForOption(setTopKOpt);
                var chatId = ctx.ParseResult.GetValueForOption(setChatIdOpt);
                var agentId = ctx.ParseResult.GetValueForOption(setAgentIdOpt);
                var model = ctx.ParseResult.GetValueForOption(setModelOpt);
                
                bool changed = false;
                
                if (datasetIds != null && datasetIds.Count > 0)
                {
                    cfg.DefaultDatasetIds = datasetIds;
                    changed = true;
                }
                
                if (topK.HasValue)
                {
                    cfg.DefaultTopK = topK.Value;
                    changed = true;
                }
                
                if (!string.IsNullOrEmpty(chatId))
                {
                    cfg.DefaultChatId = chatId;
                    changed = true;
                }
                
                if (!string.IsNullOrEmpty(agentId))
                {
                    cfg.DefaultAgentId = agentId;
                    changed = true;
                }
                
                if (!string.IsNullOrEmpty(model))
                {
                    cfg.DefaultModel = model;
                    changed = true;
                }
                
                if (!changed)
                {
                    Console.WriteLine("No values specified. Use --dataset-ids, --top-k, --chat-id, --agent-id, or --model to set values.");
                    return;
                }
                
                cfg.SaveToFile();
                Console.WriteLine("Configuration saved successfully.");
                Console.WriteLine($"Config file: {RagFlowConfig.GetConfigFilePath()}");
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config set");
                ctx.ExitCode = 1;
            }
        });
        
        var clearCmd = new Command("clear", "Clear saved configuration values");
        var clearDatasetIdsOpt = new Option<bool>("--dataset-ids", "Clear default dataset IDs");
        var clearTopKOpt = new Option<bool>("--top-k", "Clear default top-k value");
        var clearChatIdOpt = new Option<bool>("--chat-id", "Clear default chat ID");
        var clearAgentIdOpt = new Option<bool>("--agent-id", "Clear default agent ID");
        var clearModelOpt = new Option<bool>("--model", "Clear default model");
        var clearAllOpt = new Option<bool>("--all", "Clear all saved configuration");
        clearCmd.AddOption(clearDatasetIdsOpt);
        clearCmd.AddOption(clearTopKOpt);
        clearCmd.AddOption(clearChatIdOpt);
        clearCmd.AddOption(clearAgentIdOpt);
        clearCmd.AddOption(clearModelOpt);
        clearCmd.AddOption(clearAllOpt);
        clearCmd.SetHandler(ctx =>
        {
            try
            {
                var cfg = RagFlowConfig.LoadFromFile();
                
                var clearDatasetIds = ctx.ParseResult.GetValueForOption(clearDatasetIdsOpt);
                var clearTopK = ctx.ParseResult.GetValueForOption(clearTopKOpt);
                var clearChatId = ctx.ParseResult.GetValueForOption(clearChatIdOpt);
                var clearAgentId = ctx.ParseResult.GetValueForOption(clearAgentIdOpt);
                var clearModel = ctx.ParseResult.GetValueForOption(clearModelOpt);
                var clearAll = ctx.ParseResult.GetValueForOption(clearAllOpt);
                
                bool changed = false;
                
                if (clearAll)
                {
                    cfg.DefaultDatasetIds = null;
                    cfg.DefaultTopK = null;
                    cfg.DefaultChatId = null;
                    cfg.DefaultAgentId = null;
                    cfg.DefaultModel = null;
                    changed = true;
                }
                else
                {
                    if (clearDatasetIds)
                    {
                        cfg.DefaultDatasetIds = null;
                        changed = true;
                    }
                    
                    if (clearTopK)
                    {
                        cfg.DefaultTopK = null;
                        changed = true;
                    }
                    
                    if (clearChatId)
                    {
                        cfg.DefaultChatId = null;
                        changed = true;
                    }
                    
                    if (clearAgentId)
                    {
                        cfg.DefaultAgentId = null;
                        changed = true;
                    }
                    
                    if (clearModel)
                    {
                        cfg.DefaultModel = null;
                        changed = true;
                    }
                }
                
                if (!changed)
                {
                    Console.WriteLine("No values specified. Use --dataset-ids, --top-k, --chat-id, --agent-id, --model, or --all to clear values.");
                    return;
                }
                
                cfg.SaveToFile();
                Console.WriteLine("Configuration cleared successfully.");
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config clear");
                ctx.ExitCode = 1;
            }
        });
        
        command.AddCommand(showCmd);
        command.AddCommand(setCmd);
        command.AddCommand(clearCmd);
        
        // 交互式配置向导
        var wizardCmd = new Command("wizard", "Interactive configuration wizard");
        wizardCmd.SetHandler(ctx =>
        {
            try
            {
                Console.WriteLine("🔧 RAGFlow CLI 配置向导");
                Console.WriteLine(new string('=', 50));
                Console.WriteLine("这将引导您完成基本配置设置\n");
                
                var cfg = RagFlowConfig.LoadFromFile();
                bool changed = false;
                
                // 配置 Base URL
                Console.WriteLine($"当前 Base URL: {cfg.BaseUrl}");
                Console.Write("请输入新的 Base URL (直接回车保持默认 'https://ragflow.getac.com'): ");
                var baseUrlInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(baseUrlInput))
                {
                    cfg.BaseUrl = baseUrlInput;
                    changed = true;
                }
                
                // 配置 API Key
                Console.WriteLine($"\n当前 API Key: {cfg.ApiKey.Substring(0, Math.Min(20, cfg.ApiKey.Length))}...");
                Console.Write("请输入新的 API Key (直接回车保持不变): ");
                var apiKeyInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(apiKeyInput))
                {
                    cfg.ApiKey = apiKeyInput;
                    changed = true;
                }
                
                // 配置默认 Dataset IDs
                Console.WriteLine($"\n当前默认 Dataset IDs: {(cfg.DefaultDatasetIds != null && cfg.DefaultDatasetIds.Count > 0 ? string.Join(", ", cfg.DefaultDatasetIds) : "(未设置)")}");
                Console.Write("请输入默认 Dataset IDs (逗号分隔，直接回车跳过): ");
                var datasetIdsInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(datasetIdsInput))
                {
                    cfg.DefaultDatasetIds = datasetIdsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                    changed = true;
                }
                
                // 配置默认 Top-K
                Console.WriteLine($"\n当前默认 Top-K: {cfg.DefaultTopK?.ToString() ?? "(未设置)"}");
                Console.Write("请输入默认 Top-K 值 (直接回车跳过): ");
                var topKInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(topKInput) && int.TryParse(topKInput, out var topK))
                {
                    cfg.DefaultTopK = topK;
                    changed = true;
                }
                
                // 配置默认 Chat ID
                Console.WriteLine($"\n当前默认 Chat ID: {cfg.DefaultChatId ?? "(未设置)"}");
                Console.Write("请输入默认 Chat ID (直接回车跳过): ");
                var chatIdInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(chatIdInput))
                {
                    cfg.DefaultChatId = chatIdInput;
                    changed = true;
                }
                
                // 配置默认 Agent ID
                Console.WriteLine($"\n当前默认 Agent ID: {cfg.DefaultAgentId ?? "(未设置)"}");
                Console.Write("请输入默认 Agent ID (直接回车跳过): ");
                var agentIdInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(agentIdInput))
                {
                    cfg.DefaultAgentId = agentIdInput;
                    changed = true;
                }
                
                // 配置默认 Model
                Console.WriteLine($"\n当前默认 Model: {cfg.DefaultModel ?? "(未设置)"}");
                Console.Write("请输入默认 Model (直接回车跳过): ");
                var modelInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(modelInput))
                {
                    cfg.DefaultModel = modelInput;
                    changed = true;
                }
                
                // 保存配置
                if (changed)
                {
                    Console.WriteLine();
                    cfg.SaveToFile();
                    Console.WriteLine("✅ 配置已保存!");
                    Console.WriteLine($"配置文件位置：{RagFlowConfig.GetConfigFilePath()}");
                    
                    // 显示配置摘要
                    Console.WriteLine("\n📋 配置摘要:");
                    Console.WriteLine(new string('-', 50));
                    Console.WriteLine($"Base URL: {cfg.BaseUrl}");
                    Console.WriteLine($"API Key: {cfg.ApiKey.Substring(0, Math.Min(20, cfg.ApiKey.Length))}...");
                    if (cfg.DefaultDatasetIds != null && cfg.DefaultDatasetIds.Count > 0)
                        Console.WriteLine($"Dataset IDs: {string.Join(", ", cfg.DefaultDatasetIds)}");
                    if (cfg.DefaultTopK.HasValue)
                        Console.WriteLine($"Top-K: {cfg.DefaultTopK}");
                    if (!string.IsNullOrEmpty(cfg.DefaultChatId))
                        Console.WriteLine($"Chat ID: {cfg.DefaultChatId}");
                    if (!string.IsNullOrEmpty(cfg.DefaultAgentId))
                        Console.WriteLine($"Agent ID: {cfg.DefaultAgentId}");
                    if (!string.IsNullOrEmpty(cfg.DefaultModel))
                        Console.WriteLine($"Model: {cfg.DefaultModel}");
                }
                else
                {
                    Console.WriteLine("\n⚠️  未进行任何更改");
                }
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config wizard");
                ctx.ExitCode = 1;
            }
        });
        
        command.AddCommand(wizardCmd);
        
        // 环境管理命令
        var envCmd = new Command("env", "Environment management (dev/prod/etc.)");
        
        var listCmd = new Command("list", "List all available environments");
        listCmd.SetHandler(ctx =>
        {
            try
            {
                var envs = EnvironmentManager.GetAvailableEnvironments();
                Console.WriteLine("\n📂 可用环境:\n");
                foreach (var env in envs)
                {
                    var isCurrent = env == "default" ? " (当前)" : "";
                    Console.WriteLine($"  • {env}{isCurrent}");
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config env list");
                ctx.ExitCode = 1;
            }
        });
        
        var useCmd = new Command("use", "Switch to a different environment");
        var envNameOpt = new Option<string>("--name", "Environment name (e.g., dev, prod)");
        useCmd.AddOption(envNameOpt);
        useCmd.SetHandler(ctx =>
        {
            try
            {
                var envName = ctx.ParseResult.GetValueForOption(envNameOpt);
                if (string.IsNullOrEmpty(envName))
                {
                    WriteSmartError(new InvalidOperationException("--name 参数为必需"), "config env use");
                    ctx.ExitCode = 1;
                    return;
                }
                
                var manager = new EnvironmentManager();
                manager.SwitchEnvironment(envName);
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config env use");
                ctx.ExitCode = 1;
            }
        });
        
        var exportCmd = new Command("export", "Export environment configuration to file");
        var exportEnvOpt = new Option<string>("--environment", "Environment name to export");
        var exportFileOpt = new Option<string>("--file", "Output file path");
        exportCmd.AddOption(exportEnvOpt);
        exportCmd.AddOption(exportFileOpt);
        exportCmd.SetHandler(ctx =>
        {
            try
            {
                var envName = ctx.ParseResult.GetValueForOption(exportEnvOpt) ?? "default";
                var outputFile = ctx.ParseResult.GetValueForOption(exportFileOpt) ?? $"{envName}-config.json";
                EnvironmentManager.ExportEnvironment(envName, outputFile);
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config env export");
                ctx.ExitCode = 1;
            }
        });
        
        var importCmd = new Command("import", "Import environment configuration from file");
        var importEnvOpt = new Option<string>("--name", "Environment name to import to");
        var importFileOpt = new Option<string>("--file", "Input file path");
        importCmd.AddOption(importEnvOpt);
        importCmd.AddOption(importFileOpt);
        importCmd.SetHandler(ctx =>
        {
            try
            {
                var envName = ctx.ParseResult.GetValueForOption(importEnvOpt);
                var inputFile = ctx.ParseResult.GetValueForOption(importFileOpt);
                
                if (string.IsNullOrEmpty(envName) || string.IsNullOrEmpty(inputFile))
                {
                    WriteSmartError(new InvalidOperationException("--name 和 --file 参数为必需"), "config env import");
                    ctx.ExitCode = 1;
                    return;
                }
                
                EnvironmentManager.ImportEnvironment(envName, inputFile);
            }
            catch (Exception ex)
            {
                WriteSmartError(ex, "config env import");
                ctx.ExitCode = 1;
            }
        });
        
        envCmd.AddCommand(listCmd);
        envCmd.AddCommand(useCmd);
        envCmd.AddCommand(exportCmd);
        envCmd.AddCommand(importCmd);
        
        command.AddCommand(envCmd);
        
        return command;
    }

    private static Command CreateAgentCommand()
    {
        var command = new Command("agent", "Agent operations (OpenAI-compatible API)");
        
        var completeCmd = new Command("complete", "Agent completion");
        var agentIdOpt = new Option<string?>("--agent-id", "Agent ID");
        var msgOpt = new Option<string>("--message", "User message") { IsRequired = true };
        var streamOpt = new Option<bool>("--stream", "Enable streaming");
        var modelOpt = new Option<string?>("--model", "LLM model name");
        completeCmd.AddOption(agentIdOpt); completeCmd.AddOption(msgOpt); completeCmd.AddOption(streamOpt);
        completeCmd.AddOption(modelOpt);
        completeCmd.SetHandler(async ctx =>
        {
            try
            {
                var cfg = GetConfig(ctx);
                var svc = new RagFlowService(cfg.BaseUrl, cfg.ApiKey);
                
                // 使用配置文件中的默认 agent-id 和 model（如果命令行未指定）
                var agentId = ctx.ParseResult.GetValueForOption(agentIdOpt) ?? cfg.DefaultAgentId;
                var model = ctx.ParseResult.GetValueForOption(modelOpt) ?? cfg.DefaultModel ?? "qwen-plus";
                
                if (string.IsNullOrEmpty(agentId))
                {
                    WriteSmartError(new InvalidOperationException("Agent ID is required"), "agent complete");
                    ctx.ExitCode = 1;
                    return;
                }
                
                var messages = new List<ChatMessage> { new() { Role = "user", Content = ctx.ParseResult.GetValueForOption(msgOpt)! } };
                var response = await svc.AgentCompletionAsync(agentId,
                    messages, model: model, stream: ctx.ParseResult.GetValueForOption(streamOpt));
                if (string.IsNullOrEmpty(response))
                {
                    WriteSmartError(new InvalidOperationException("Empty response from API"), "agent complete");
                    ctx.ExitCode = 1;
                }
                else
                {
                    Console.WriteLine(response);
                }
            }
            catch (RagFlowException ex) { WriteSmartError(ex, "agent complete"); ctx.ExitCode = 1; }
            catch (Exception ex) { WriteSmartError(ex, "agent complete"); ctx.ExitCode = 1; }
        });
        
        command.AddCommand(completeCmd);
        return command;
    }
}
