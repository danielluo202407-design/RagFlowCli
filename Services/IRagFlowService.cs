using RagFlowCli.Models;

namespace RagFlowCli.Services;

public interface IRagFlowService
{
    // Dataset operations
    Task<Dataset> CreateDatasetAsync(
        string name,
        string? description = null,
        string? avatar = null,
        string? embeddingModel = null,
        string? permission = null,
        string? chunkMethod = null,
        ParserConfig? parserConfig = null,
        CancellationToken cancellationToken = default);

    Task<bool?> DeleteDatasetsAsync(List<string>? ids = null, CancellationToken cancellationToken = default);

    Task<bool> UpdateDatasetAsync(
        string datasetId,
        string? name = null,
        string? description = null,
        string? avatar = null,
        string? embeddingModel = null,
        string? permission = null,
        int? pagerank = null,
        string? chunkMethod = null,
        ParserConfig? parserConfig = null,
        CancellationToken cancellationToken = default);

    Task<List<Dataset>> ListDatasetsAsync(
        int page = 1,
        int pageSize = 30,
        string? orderby = null,
        bool? desc = null,
        string? name = null,
        string? id = null,
        CancellationToken cancellationToken = default);

    Task<KnowledgeGraph?> GetKnowledgeGraphAsync(string datasetId, CancellationToken cancellationToken = default);

    Task<bool> DeleteKnowledgeGraphAsync(string datasetId, CancellationToken cancellationToken = default);

    // Document operations
    Task<List<Document>> UploadDocumentsAsync(string datasetId, List<string> filePaths, CancellationToken cancellationToken = default);

    Task<bool> UpdateDocumentAsync(
        string datasetId,
        string documentId,
        string? name = null,
        Dictionary<string, object>? metaFields = null,
        string? chunkMethod = null,
        ParserConfig? parserConfig = null,
        CancellationToken cancellationToken = default);

    Task<byte[]> DownloadDocumentAsync(string datasetId, string documentId, CancellationToken cancellationToken = default);

    Task<List<Document>> ListDocumentsAsync(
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
        CancellationToken cancellationToken = default);

    Task<bool> DeleteDocumentsAsync(string datasetId, List<string>? ids = null, CancellationToken cancellationToken = default);

    Task<bool> ParseDocumentsAsync(string datasetId, List<string> documentIds, CancellationToken cancellationToken = default);

    Task<bool> StopParsingDocumentsAsync(string datasetId, List<string> documentIds, CancellationToken cancellationToken = default);

    // Chunk operations
    Task<Chunk> AddChunkAsync(
        string datasetId,
        string documentId,
        string content,
        List<string>? importantKeywords = null,
        List<string>? questions = null,
        CancellationToken cancellationToken = default);

    Task<(List<Chunk> Chunks, Document? Doc, int Total)> ListChunksAsync(
        string datasetId,
        string documentId,
        string? keywords = null,
        int page = 1,
        int pageSize = 1024,
        string? id = null,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteChunksAsync(string datasetId, string documentId, List<string>? chunkIds = null, CancellationToken cancellationToken = default);

    Task<bool> UpdateChunkAsync(
        string datasetId,
        string documentId,
        string chunkId,
        string? content = null,
        List<string>? importantKeywords = null,
        bool? available = null,
        CancellationToken cancellationToken = default);

    // Retrieval operations
    Task<RetrievalResult> RetrieveAsync(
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
        CancellationToken cancellationToken = default);

    // Chat operations
    Task<List<Chat>> ListChatsAsync(
        int page = 1,
        int pageSize = 30,
        string? id = null,
        string? name = null,
        string? orderby = null,
        bool? desc = null,
        CancellationToken cancellationToken = default);

    Task<Chat> CreateChatAsync(
        string name,
        List<string> datasetIds,
        string? avatar = null,
        ChatLlmConfig? llm = null,
        ChatPromptConfig? prompt = null,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateChatAsync(
        string chatId,
        string? name = null,
        string? avatar = null,
        List<string>? datasetIds = null,
        ChatLlmConfig? llm = null,
        ChatPromptConfig? prompt = null,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteChatsAsync(List<string>? ids = null, CancellationToken cancellationToken = default);

    Task<string> ChatCompletionAsync(
        string chatId,
        List<ChatMessage> messages,
        string model = "qwen-plus",
        bool stream = false,
        CancellationToken cancellationToken = default);

    // Session operations
    Task<Session> CreateSessionAsync(string chatId, CancellationToken cancellationToken = default);

    Task<List<Session>> ListSessionsAsync(
        string chatId,
        int page = 1,
        int pageSize = 30,
        string? id = null,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteSessionsAsync(string chatId, List<string>? ids = null, CancellationToken cancellationToken = default);

    // Agent operations
    Task<string> AgentCompletionAsync(
        string agentId,
        List<ChatMessage> messages,
        string model = "qwen-plus",
        bool stream = false,
        CancellationToken cancellationToken = default);
}
