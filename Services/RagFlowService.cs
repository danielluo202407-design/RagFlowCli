using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using RagFlowCli.Models;

namespace RagFlowCli.Services;

/// <summary>
/// RAGFlow API 服务 - 提供所有 API 操作的封装
/// </summary>
public class RagFlowService : IRagFlowService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    
    /// <summary>
    /// 共享的 HttpClient 单例实例
    /// 避免每次创建新实例导致 socket 耗尽
    /// </summary>
    private static readonly HttpClient SharedHttpClient = new HttpClient();
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// 创建 RagFlowService 实例
    /// </summary>
    /// <param name="baseUrl">RAGFlow API 基础 URL</param>
    /// <param name="apiKey">API 密钥</param>
    public RagFlowService(string baseUrl, string apiKey)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        
        // 使用静态单例 HttpClient，避免 socket 耗尽
        _httpClient = SharedHttpClient;
        
        // 配置请求头
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        
        // 设置超时（30 秒）
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    /// <summary>
    /// 用于测试的构造函数（注入 HttpClient）
    /// </summary>
    /// <param name="httpClient">注入的 HttpClient 实例</param>
    /// <param name="baseUrl">RAGFlow API 基础 URL</param>
    /// <param name="apiKey">API 密钥</param>
    internal RagFlowService(HttpClient httpClient, string baseUrl, string apiKey)
    {
        _httpClient = httpClient;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    private string ApiUrl(string path) => $"{_baseUrl}{path}";

    private async Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken = default) where T : class
    {
        var response = await _httpClient.GetAsync(ApiUrl(path), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        
        // 首先尝试解析为 ApiResponse<T>
        try
        {
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content, JsonOptions);
            
            if (apiResponse?.Code != 0)
            {
                throw new RagFlowException(apiResponse?.Code ?? -1, apiResponse?.Message ?? "Unknown error");
            }

            return apiResponse?.Data;
        }
        catch (JsonException)
        {
            // 如果 ApiResponse 解析失败，尝试直接解析为 T
            try
            {
                return JsonSerializer.Deserialize<T>(content, JsonOptions);
            }
            catch (JsonException innerEx)
            {
                throw new RagFlowException(-1, $"JSON 解析失败。原始响应: {content.Substring(0, Math.Min(500, content.Length))}... 错误: {innerEx.Message}");
            }
        }
    }

    private async Task<T?> PostAsync<T>(string path, object? body = null, CancellationToken cancellationToken = default) where T : class
    {
        var content = body != null 
            ? new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json")
            : new StringContent("{}", Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(ApiUrl(path), content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, JsonOptions);

        if (apiResponse?.Code != 0)
        {
            throw new RagFlowException(apiResponse?.Code ?? -1, apiResponse?.Message ?? "Unknown error");
        }

        return apiResponse?.Data;
    }

    private async Task<T?> PutAsync<T>(string path, object? body = null, CancellationToken cancellationToken = default) where T : class
    {
        var content = body != null
            ? new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json")
            : new StringContent("{}", Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Put, ApiUrl(path))
        {
            Content = content
        };

        var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, JsonOptions);

        if (apiResponse?.Code != 0)
        {
            throw new RagFlowException(apiResponse?.Code ?? -1, apiResponse?.Message ?? "Unknown error");
        }

        return apiResponse?.Data;
    }

    private async Task<T?> DeleteAsync<T>(string path, object? body = null, CancellationToken cancellationToken = default) where T : class
    {
        var content = body != null
            ? new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json")
            : new StringContent("{}", Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Delete, ApiUrl(path))
        {
            Content = content
        };

        var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, JsonOptions);
        
        if (apiResponse?.Code != 0)
        {
            throw new RagFlowException(apiResponse?.Code ?? -1, apiResponse?.Message ?? "Unknown error");
        }
        
        return apiResponse?.Data;
    }

    private async Task<byte[]> GetBytesAsync(string path, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(ApiUrl(path), cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    private async Task<T?> UploadFileAsync<T>(string path, List<string> filePaths, CancellationToken cancellationToken = default) where T : class
    {
        using var multipartContent = new MultipartFormDataContent();

        foreach (var filePath in filePaths)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            var fileName = Path.GetFileName(filePath);
            var fileContent = new ByteArrayContent(await File.ReadAllBytesAsync(filePath, cancellationToken));
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            multipartContent.Add(fileContent, "file", fileName);
        }

        var response = await _httpClient.PostAsync(ApiUrl(path), multipartContent, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, JsonOptions);

        if (apiResponse?.Code != 0)
        {
            throw new RagFlowException(apiResponse?.Code ?? -1, apiResponse?.Message ?? "Unknown error");
        }

        return apiResponse?.Data;
    }

    // Dataset operations
    public async Task<Dataset> CreateDatasetAsync(
        string name,
        string? description = null,
        string? avatar = null,
        string? embeddingModel = null,
        string? permission = null,
        string? chunkMethod = null,
        ParserConfig? parserConfig = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            name,
            avatar,
            description,
            embeddingModel,
            permission,
            chunkMethod,
            parserConfig
        };

        var result = await PostAsync<Dataset>("/api/v1/datasets", body, cancellationToken);
        return result ?? throw new RagFlowException(-1, "Failed to create dataset");
    }

    public async Task<bool?> DeleteDatasetsAsync(List<string>? ids = null, CancellationToken cancellationToken = default)
    {
        var body = new { ids };
        var result = await DeleteAsync<SuccessResponse>("/api/v1/datasets", body, cancellationToken);
        return result?.Success;
    }

    public async Task<bool> UpdateDatasetAsync(
        string datasetId,
        string? name = null,
        string? description = null,
        string? avatar = null,
        string? embeddingModel = null,
        string? permission = null,
        int? pagerank = null,
        string? chunkMethod = null,
        ParserConfig? parserConfig = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            name,
            description,
            avatar,
            embeddingModel,
            permission,
            pagerank,
            chunkMethod,
            parserConfig
        };

        var result = await PutAsync<SuccessResponse>($"/api/v1/datasets/{datasetId}", body, cancellationToken);
        return result?.Success ?? true;
    }

    public async Task<List<Dataset>> ListDatasetsAsync(
        int page = 1,
        int pageSize = 30,
        string? orderby = null,
        bool? desc = null,
        string? name = null,
        string? id = null,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (page != 1) queryParams.Add($"page={page}");
        if (pageSize != 30) queryParams.Add($"page_size={pageSize}");
        if (!string.IsNullOrEmpty(orderby)) queryParams.Add($"orderby={orderby}");
        if (desc.HasValue) queryParams.Add($"desc={desc.Value.ToString().ToLower()}");
        if (!string.IsNullOrEmpty(name)) queryParams.Add($"name={name}");
        if (!string.IsNullOrEmpty(id)) queryParams.Add($"id={id}");

        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var response = await _httpClient.GetAsync(ApiUrl($"/api/v1/datasets{queryString}"), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<Dataset>>>(content, JsonOptions);
        
        if (apiResponse?.Code != 0)
        {
            throw new RagFlowException(apiResponse?.Code ?? -1, apiResponse?.Message ?? "Unknown error");
        }
        
        return apiResponse?.Data ?? new List<Dataset>();
    }

    public async Task<KnowledgeGraph?> GetKnowledgeGraphAsync(string datasetId, CancellationToken cancellationToken = default)
    {
        return await GetAsync<KnowledgeGraph>($"/api/v1/datasets/{datasetId}/knowledge_graph", cancellationToken);
    }

    public async Task<bool> DeleteKnowledgeGraphAsync(string datasetId, CancellationToken cancellationToken = default)
    {
        var result = await DeleteAsync<SuccessResponse>($"/api/v1/datasets/{datasetId}/knowledge_graph", null, cancellationToken);
        return result?.Success ?? true;
    }

    // Document operations
    public async Task<List<Document>> UploadDocumentsAsync(
        string datasetId,
        List<string> filePaths,
        CancellationToken cancellationToken = default)
    {
        var result = await UploadFileAsync<List<Document>>(
            $"/api/v1/datasets/{datasetId}/documents",
            filePaths,
            cancellationToken);
        
        return result ?? new List<Document>();
    }

    public async Task<bool> UpdateDocumentAsync(
        string datasetId,
        string documentId,
        string? name = null,
        Dictionary<string, object>? metaFields = null,
        string? chunkMethod = null,
        ParserConfig? parserConfig = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            name,
            meta_fields = metaFields,
            chunk_method = chunkMethod,
            parser_config = parserConfig
        };

        var result = await PutAsync<SuccessResponse>(
            $"/api/v1/datasets/{datasetId}/documents/{documentId}",
            body,
            cancellationToken);
        
        return result?.Success ?? true;
    }

    public async Task<byte[]> DownloadDocumentAsync(
        string datasetId,
        string documentId,
        CancellationToken cancellationToken = default)
    {
        return await GetBytesAsync($"/api/v1/datasets/{datasetId}/documents/{documentId}", cancellationToken);
    }

    public async Task<List<Document>> ListDocumentsAsync(
        string datasetId,
        int page = 1,
        int pageSize = 30,
        string? keywords = null,
        string? id = null,
        string? name = null,
        long? createTimeFrom = null,
        long? createTimeTo = null,
        List<string>? suffix = null,
        List<string>? run = null,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (page != 1) queryParams.Add($"page={page}");
        if (pageSize != 30) queryParams.Add($"page_size={pageSize}");
        if (!string.IsNullOrEmpty(keywords)) queryParams.Add($"keywords={keywords}");
        if (!string.IsNullOrEmpty(id)) queryParams.Add($"id={id}");
        if (!string.IsNullOrEmpty(name)) queryParams.Add($"name={name}");
        if (createTimeFrom.HasValue) queryParams.Add($"create_time_from={createTimeFrom}");
        if (createTimeTo.HasValue) queryParams.Add($"create_time_to={createTimeTo}");
        if (suffix != null && suffix.Count > 0) queryParams.Add($"suffix={string.Join(",", suffix)}");
        if (run != null && run.Count > 0) queryParams.Add($"run={string.Join(",", run)}");

        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        
        // 文档列表 API 返回的是 { "code": 0, "data": { "docs": [...], ... } } 格式
        var response = await _httpClient.GetAsync(ApiUrl($"/api/v1/datasets/{datasetId}/documents{queryString}"), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        
        try
        {
            // 尝试解析为包含 docs 的响应格式
            var docsResponse = JsonSerializer.Deserialize<DocumentsListResponse>(content, JsonOptions);
            if (docsResponse?.Code == 0 && docsResponse.Data?.Docs != null)
            {
                return docsResponse.Data.Docs;
            }
            
            // 尝试解析为直接的数组格式
            var directResponse = JsonSerializer.Deserialize<ApiResponse<List<Document>>>(content, JsonOptions);
            if (directResponse?.Code == 0 && directResponse.Data != null)
            {
                return directResponse.Data;
            }
            
            return new List<Document>();
        }
        catch (JsonException)
        {
            return new List<Document>();
        }
    }

    public async Task<bool> DeleteDocumentsAsync(
        string datasetId,
        List<string>? ids = null,
        CancellationToken cancellationToken = default)
    {
        var body = new { ids };
        var result = await DeleteAsync<SuccessResponse>(
            $"/api/v1/datasets/{datasetId}/documents",
            body,
            cancellationToken);
        
        return result?.Success ?? true;
    }

    public async Task<bool> ParseDocumentsAsync(
        string datasetId,
        List<string> documentIds,
        CancellationToken cancellationToken = default)
    {
        var body = new { document_ids = documentIds };
        var result = await PostAsync<SuccessResponse>(
            $"/api/v1/datasets/{datasetId}/chunks",
            body,
            cancellationToken);
        
        return result?.Success ?? true;
    }

    public async Task<bool> StopParsingDocumentsAsync(
        string datasetId,
        List<string> documentIds,
        CancellationToken cancellationToken = default)
    {
        var body = new { document_ids = documentIds };
        var result = await DeleteAsync<SuccessResponse>(
            $"/api/v1/datasets/{datasetId}/chunks",
            body,
            cancellationToken);
        
        return result?.Success ?? true;
    }

    // Chunk operations
    public async Task<Chunk> AddChunkAsync(
        string datasetId,
        string documentId,
        string content,
        List<string>? importantKeywords = null,
        List<string>? questions = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            content,
            important_keywords = importantKeywords,
            questions
        };

        var result = await PostAsync<Chunk>(
            $"/api/v1/datasets/{datasetId}/documents/{documentId}/chunks",
            body,
            cancellationToken);
        
        return result ?? throw new RagFlowException(-1, "Failed to add chunk");
    }

    public async Task<(List<Chunk> Chunks, Document? Doc, int Total)> ListChunksAsync(
        string datasetId,
        string documentId,
        string? keywords = null,
        int page = 1,
        int pageSize = 1024,
        string? id = null,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(keywords)) queryParams.Add($"keywords={keywords}");
        if (page != 1) queryParams.Add($"page={page}");
        if (pageSize != 1024) queryParams.Add($"page_size={pageSize}");
        if (!string.IsNullOrEmpty(id)) queryParams.Add($"id={id}");

        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var response = await GetAsync<ChunksListResponse>(
            $"/api/v1/datasets/{datasetId}/documents/{documentId}/chunks{queryString}",
            cancellationToken);
        
        return (response?.Chunks ?? new List<Chunk>(), response?.Doc, response?.Total ?? 0);
    }

    public async Task<bool> DeleteChunksAsync(
        string datasetId,
        string documentId,
        List<string>? chunkIds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new { chunk_ids = chunkIds };
        var result = await DeleteAsync<SuccessResponse>(
            $"/api/v1/datasets/{datasetId}/documents/{documentId}/chunks",
            body,
            cancellationToken);
        
        return result?.Success ?? true;
    }

    public async Task<bool> UpdateChunkAsync(
        string datasetId,
        string documentId,
        string chunkId,
        string? content = null,
        List<string>? importantKeywords = null,
        bool? available = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            content,
            important_keywords = importantKeywords,
            available
        };

        var result = await PutAsync<SuccessResponse>(
            $"/api/v1/datasets/{datasetId}/documents/{documentId}/chunks/{chunkId}",
            body,
            cancellationToken);
        
        return result?.Success ?? true;
    }

    // Retrieval
    public async Task<RetrievalResult> RetrieveAsync(
        string question,
        List<string>? datasetIds = null,
        List<string>? documentIds = null,
        int page = 1,
        int pageSize = 30,
        double? similarityThreshold = null,
        double? vectorSimilarityWeight = null,
        int? topK = null,
        string? rerankId = null,
        bool? keyword = null,
        bool? highlight = null,
        List<string>? crossLanguages = null,
        MetadataCondition? metadataCondition = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            question,
            dataset_ids = datasetIds ?? new List<string>(),
            document_ids = documentIds ?? new List<string>(),
            page,
            page_size = pageSize,
            similarity_threshold = similarityThreshold ?? 0.2,
            vector_similarity_weight = vectorSimilarityWeight ?? 0.3,
            top_k = topK ?? 1024,
            rerank_id = rerankId,
            keyword = keyword ?? false,
            highlight = highlight ?? false,
            cross_languages = crossLanguages,
            metadata_condition = metadataCondition
        };

        var result = await PostAsync<RetrievalResult>("/api/v1/retrieval", body, cancellationToken);
        return result ?? throw new RagFlowException(-1, "Retrieval failed");
    }

    // Chat operations
    public async Task<List<Chat>> ListChatsAsync(
        int page = 1,
        int pageSize = 30,
        string? id = null,
        string? name = null,
        string? orderby = null,
        bool? desc = null,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (page != 1) queryParams.Add($"page={page}");
        if (pageSize != 30) queryParams.Add($"page_size={pageSize}");
        if (!string.IsNullOrEmpty(id)) queryParams.Add($"id={id}");
        if (!string.IsNullOrEmpty(name)) queryParams.Add($"name={name}");
        if (!string.IsNullOrEmpty(orderby)) queryParams.Add($"orderby={orderby}");
        if (desc.HasValue) queryParams.Add($"desc={desc.Value.ToString().ToLower()}");

        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var response = await GetAsync<List<Chat>>($"/api/v1/chats{queryString}", cancellationToken);
        
        return response ?? new List<Chat>();
    }

    public async Task<Chat> CreateChatAsync(
        string name,
        List<string> datasetIds,
        string? avatar = null,
        ChatLlmConfig? llm = null,
        ChatPromptConfig? prompt = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            name,
            avatar,
            dataset_ids = datasetIds,
            llm,
            prompt
        };

        var result = await PostAsync<Chat>("/api/v1/chats", body, cancellationToken);
        return result ?? throw new RagFlowException(-1, "Failed to create chat");
    }

    public async Task<bool> UpdateChatAsync(
        string chatId,
        string? name = null,
        string? avatar = null,
        List<string>? datasetIds = null,
        ChatLlmConfig? llm = null,
        ChatPromptConfig? prompt = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            name,
            avatar,
            dataset_ids = datasetIds,
            llm,
            prompt
        };

        var result = await PutAsync<SuccessResponse>($"/api/v1/chats/{chatId}", body, cancellationToken);
        return result?.Success ?? true;
    }

    public async Task<bool> DeleteChatsAsync(List<string>? ids = null, CancellationToken cancellationToken = default)
    {
        var body = new { ids };
        var result = await DeleteAsync<SuccessResponse>("/api/v1/chats", body, cancellationToken);
        return result?.Success ?? true;
    }

    // OpenAI-compatible API
    public async Task<string> ChatCompletionAsync(
        string chatId,
        List<ChatMessage> messages,
        string model = "qwen-plus",
        bool stream = false,
        CancellationToken cancellationToken = default)
    {
        // Use dictionary to control exact JSON property names
        var body = new Dictionary<string, object>
        {
            ["model"] = model,
            ["messages"] = messages.Select(m => new Dictionary<string, string>
            {
                ["role"] = m.Role,
                ["content"] = m.Content
            }).ToList<object>(),
            ["stream"] = stream
        };

        if (stream)
        {
            // For streaming, we need to handle SSE
            return await ChatCompletionStreamAsync(chatId, body, cancellationToken);
        }
        else
        {
            // Make the HTTP request directly to handle different response formats
            var jsonBody = JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });
            
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(ApiUrl($"/api/v1/chats_openai/{chatId}/chat/completions"), content, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            
            // Check if response is success
            if (!response.IsSuccessStatusCode)
            {
                throw new RagFlowException((int)response.StatusCode, $"HTTP Error: {response.ReasonPhrase}\nResponse: {responseContent}");
            }
            
            // RAGFlow returns direct OpenAI format, NOT wrapped in ApiResponse
            var chatResponse = JsonSerializer.Deserialize<ChatCompletionResponse>(responseContent, JsonOptions);
            
            if (chatResponse?.Choices?.FirstOrDefault()?.Message?.Content == null)
            {
                throw new RagFlowException(-1, $"Invalid response format: {responseContent}");
            }
            
            return chatResponse.Choices.First().Message.Content;
        }
    }

    private async Task<string> ChatCompletionStreamAsync(
        string chatId,
        object body,
        CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl($"/api/v1/chats_openai/{chatId}/chat/completions"))
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body, JsonOptions),
                Encoding.UTF8,
                "application/json")
        };

        var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        var content = new StringBuilder();
        while (!cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (line == null) break;
            if (line.StartsWith("data: "))
            {
                var data = line.Substring(6);
                if (data.Trim() == "[DONE]")
                {
                    break;
                }

                try
                {
                    var chunk = JsonSerializer.Deserialize<ChatCompletionChunk>(data, JsonOptions);
                    if (chunk?.Choices?.FirstOrDefault()?.Delta?.Content != null)
                    {
                        content.Append(chunk.Choices.FirstOrDefault()?.Delta?.Content ?? string.Empty);
                    }
                }
                catch (JsonException)
                {
                    // 忽略部分 JSON 解析错误（流式传输中的正常现象）
                }
            }
        }

        return content.ToString();
    }

    // Agent 补全（OpenAI 兼容 API）
    public async Task<string> AgentCompletionAsync(
        string agentId,
        List<ChatMessage> messages,
        string model = "qwen-plus",
        bool stream = false,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object>
        {
            ["model"] = model,
            ["messages"] = messages.Select(m => new Dictionary<string, string>
            {
                ["role"] = m.Role,
                ["content"] = m.Content
            }).ToList<object>(),
            ["stream"] = stream
        };

        if (stream)
        {
            return await AgentCompletionStreamAsync(agentId, body, cancellationToken);
        }
        else
        {
            var jsonBody = JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });
            
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(ApiUrl($"/api/v1/agents_openai/{agentId}/chat/completions"), content, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                throw new RagFlowException((int)response.StatusCode, $"HTTP Error: {response.ReasonPhrase}\nResponse: {responseContent}");
            }
            
            var agentResponse = JsonSerializer.Deserialize<ChatCompletionResponse>(responseContent, JsonOptions);
            
            if (agentResponse?.Choices?.FirstOrDefault()?.Message?.Content == null)
            {
                throw new RagFlowException(-1, $"Invalid response format: {responseContent}");
            }
            
            return agentResponse.Choices.First().Message.Content;
        }
    }

    private async Task<string> AgentCompletionStreamAsync(
        string agentId,
        object body,
        CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl($"/api/v1/agents_openai/{agentId}/chat/completions"))
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body, JsonOptions),
                Encoding.UTF8,
                "application/json")
        };

        var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        var content = new StringBuilder();
        while (!cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (line == null) break;
            if (line.StartsWith("data: "))
            {
                var data = line.Substring(6);
                if (data.Trim() == "[DONE]")
                {
                    break;
                }

                try
                {
                    var chunk = JsonSerializer.Deserialize<ChatCompletionChunk>(data, JsonOptions);
                    if (chunk?.Choices?.FirstOrDefault()?.Delta?.Content != null)
                    {
                        content.Append(chunk.Choices.FirstOrDefault()?.Delta?.Content ?? string.Empty);
                    }
                }
                catch (JsonException)
                {
                    // 忽略部分 JSON 解析错误（流式传输中的正常现象）
                }
            }
        }

        return content.ToString();
    }

    // Session Management
    public async Task<Session> CreateSessionAsync(
        string chatId,
        CancellationToken cancellationToken = default)
    {
        var body = new { };
        var result = await PostAsync<Session>($"/api/v1/chats/{chatId}/sessions", body, cancellationToken);
        return result ?? throw new RagFlowException(-1, "Failed to create session");
    }

    public async Task<List<Session>> ListSessionsAsync(
        string chatId,
        int page = 1,
        int pageSize = 30,
        string? id = null,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (page != 1) queryParams.Add($"page={page}");
        if (pageSize != 30) queryParams.Add($"page_size={pageSize}");
        if (!string.IsNullOrEmpty(id)) queryParams.Add($"id={id}");

        var query = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var result = await GetAsync<ApiResponse<List<Session>>>($"/api/v1/chats/{chatId}/sessions{query}", cancellationToken);
        return result?.Data ?? new List<Session>();
    }

    public async Task<bool> DeleteSessionsAsync(
        string chatId,
        List<string>? ids = null,
        CancellationToken cancellationToken = default)
    {
        var body = ids != null ? new { ids } : new { ids = new List<string>() };
        var result = await PostAsync<ApiResponse<bool>>($"/api/v1/chats/{chatId}/sessions/delete", body, cancellationToken);
        return result?.Data ?? false;
    }
}

public class RagFlowException : Exception
{
    public int Code { get; }

    public RagFlowException(int code, string message) : base(message)
    {
        Code = code;
    }
}
