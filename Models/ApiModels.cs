using System.Text.Json.Serialization;

namespace RagFlowCli.Models;

public class ApiResponse<T>
{
    public int Code { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
}

public class Dataset
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Avatar { get; set; }
    public string ChunkMethod { get; set; } = "naive";
    public string EmbeddingModel { get; set; } = string.Empty;
    public string Permission { get; set; } = "me";
    public ParserConfig? ParserConfig { get; set; }
    public int ChunkCount { get; set; }
    public int DocumentCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public long CreateTime { get; set; }
    public long UpdateTime { get; set; }
}

public class ParserConfig
{
    public int ChunkTokenNum { get; set; } = 512;
    public string Delimiter { get; set; } = "\n";
    public bool Html4Excel { get; set; } = false;
    public string LayoutRecognize { get; set; } = "DeepDOC";
    public RaptorConfig? Raptor { get; set; }
    public GraphragConfig? Graphrag { get; set; }
    public int TaskPageSize { get; set; } = 12;
    public List<string>? TagKbIds { get; set; }
}

public class RaptorConfig
{
    public bool UseRaptor { get; set; } = false;
}

public class GraphragConfig
{
    public bool UseGraphrag { get; set; } = false;
}

public class Document
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Type { get; set; } = string.Empty;
    public string ChunkMethod { get; set; } = "naive";
    public string Run { get; set; } = "UNSTART";
    public string Status { get; set; } = string.Empty;
    public int Progress { get; set; }
    public int TokenCount { get; set; }
    public int ChunkCount { get; set; }
    public long? CreateTime { get; set; }
    public long? UpdateTime { get; set; }
    public ParserConfig? ParserConfig { get; set; }
}

public class Chunk
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty;
    public string DatasetId { get; set; } = string.Empty;
    public List<string> ImportantKeywords { get; set; } = new();
    public List<string> Questions { get; set; } = new();
    public bool Available { get; set; } = true;
    public double? Similarity { get; set; }
}

public class Chat
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Avatar { get; set; }
    public List<string> DatasetIds { get; set; } = new();
    public ChatLlmConfig? Llm { get; set; }
    public ChatPromptConfig? Prompt { get; set; }
}

public class ChatLlmConfig
{
    public string ModelName { get; set; } = string.Empty;
    public float Temperature { get; set; } = 0.1f;
    public float TopP { get; set; } = 0.3f;
    public float PresencePenalty { get; set; } = 0.4f;
    public float FrequencyPenalty { get; set; } = 0.7f;
}

public class ChatPromptConfig
{
    public double SimilarityThreshold { get; set; } = 0.2;
    public double KeywordsSimilarityWeight { get; set; } = 0.7;
    public int TopN { get; set; } = 6;
    public List<PromptVariable> Variables { get; set; } = new();
    public string RerankModel { get; set; } = string.Empty;
    public string EmptyResponse { get; set; } = string.Empty;
    public string Opener { get; set; } = "Hi! I am your assistant, can I help you?";
    public bool ShowQuote { get; set; } = true;
    public string Prompt { get; set; } = string.Empty;
}

public class PromptVariable
{
    public string Key { get; set; } = string.Empty;
    public bool Optional { get; set; }
}

public class RetrievalRequest
{
    public string Question { get; set; } = string.Empty;
    public List<string>? DatasetIds { get; set; }
    public List<string>? DocumentIds { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 30;
    public double SimilarityThreshold { get; set; } = 0.2;
    public double VectorSimilarityWeight { get; set; } = 0.3;
    public int TopK { get; set; } = 1024;
    public string? RerankId { get; set; }
    public bool Keyword { get; set; } = false;
    public bool Highlight { get; set; } = false;
    public List<string>? CrossLanguages { get; set; }
    public MetadataCondition? MetadataCondition { get; set; }
}

public class MetadataCondition
{
    public List<MetadataFilter> Conditions { get; set; } = new();
}

public class MetadataFilter
{
    public string Name { get; set; } = string.Empty;
    public string ComparisonOperator { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class RetrievalResult
{
    public List<RetrievalChunk> Chunks { get; set; } = new();
    public List<DocAgg> DocAggs { get; set; } = new();
    public int Total { get; set; }
}

public class RetrievalChunk
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty;
    public string DatasetId { get; set; } = string.Empty;
    public string DocumentName { get; set; } = string.Empty;
    public string? Highlight { get; set; }
    public double Similarity { get; set; }
    public double TermSimilarity { get; set; }
    public double VectorSimilarity { get; set; }
    public List<string> ImportantKeywords { get; set; } = new();
}

public class DocAgg
{
    public string DocId { get; set; } = string.Empty;
    public string DocName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class KnowledgeGraph
{
    public GraphData? Graph { get; set; }
    public Dictionary<string, object>? MindMap { get; set; }
}

public class GraphData
{
    public bool Directed { get; set; }
    public bool Multigraph { get; set; }
    public List<GraphNode> Nodes { get; set; } = new();
    public List<GraphEdge> Edges { get; set; } = new();
}

public class GraphNode
{
    public string Id { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double Pagerank { get; set; }
    public int Rank { get; set; }
    public List<string> SourceId { get; set; } = new();
}

public class GraphEdge
{
    public string Source { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Keywords { get; set; } = new();
    public double Weight { get; set; }
    public List<string> SourceId { get; set; } = new();
}

public class SuccessResponse
{
    public bool? Success { get; set; }
}

// Chat 相关模型
public class ChatMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = "user";
    
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

public class ChatCompletionResponse
{
    [JsonPropertyName("choices")]
    public List<ChatCompletionChoice> Choices { get; set; } = new();
    
    [JsonPropertyName("created")]
    public long Created { get; set; }
    
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;
    
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;
    
    [JsonPropertyName("usage")]
    public Usage? Usage { get; set; }
}

public class ChatCompletionChoice
{
    public string FinishReason { get; set; } = string.Empty;
    public int Index { get; set; }
    public ChatMessage? Message { get; set; }
}

public class ChatCompletionChunk
{
    public List<ChunkChoice> Choices { get; set; } = new();
    public long Created { get; set; }
    public string Id { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Object { get; set; } = string.Empty;
}

public class ChunkChoice
{
    public Delta? Delta { get; set; }
    public int Index { get; set; }
}

public class Delta
{
    public string? Content { get; set; }
    public string? Role { get; set; }
}

public class Usage
{
    public int CompletionTokens { get; set; }
    public int PromptTokens { get; set; }
    public int TotalTokens { get; set; }
}

// Session 模型
public class Session
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("chat_id")]
    public string ChatId { get; set; } = string.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("create_time")]
    public long CreateTime { get; set; }
    
    [JsonPropertyName("create_date")]
    public string CreateDate { get; set; } = string.Empty;
    
    [JsonPropertyName("update_time")]
    public long UpdateTime { get; set; }
    
    [JsonPropertyName("update_date")]
    public string UpdateDate { get; set; } = string.Empty;
    
    [JsonPropertyName("message")]
    public List<ChatMessage> Message { get; set; } = new();
}

// Chunk 列表响应
public class ChunksListResponse
{
    public List<Chunk> Chunks { get; set; } = new();
    public Document? Doc { get; set; }
    public int Total { get; set; }
}

// 文档列表响应
public class DocumentsListResponse
{
    public int Code { get; set; }
    public DocumentsListData? Data { get; set; }
}

public class DocumentsListData
{
    public List<Document> Docs { get; set; } = new();
    public int Total { get; set; }
}
