using System.Net;
using System.Text;
using System.Text.Json;
using Moq;
using Moq.Protected;
using Xunit;
using RagFlowCli.Models;
using RagFlowCli.Services;

namespace RagFlowCli.Tests;

/// <summary>
/// Mock HTTP message handler for testing
/// </summary>
public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly string _responseContent;
    private readonly HttpStatusCode _statusCode;
    
    public MockHttpMessageHandler(string responseContent, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        _responseContent = responseContent;
        _statusCode = statusCode;
    }
    
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"MockHttpMessageHandler: Request URL = {request.RequestUri}");
        Console.WriteLine($"MockHttpMessageHandler: Response Content = {_responseContent}");
        return Task.FromResult(new HttpResponseMessage
        {
            StatusCode = _statusCode,
            Content = new StringContent(_responseContent, Encoding.UTF8, "application/json")
        });
    }
}

public class ServicesTests
{
    private readonly string _testBaseUrl = "https://test.ragflow.com";
    private readonly string _testApiKey = "test-api-key-12345";
    private readonly JsonSerializerOptions _jsonOptions;
    
    public ServicesTests()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }
    
    private HttpClient CreateMockHttpClient(string responseContent, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var mockHttpMessageHandler = new MockHttpMessageHandler(responseContent, statusCode);
        return new HttpClient(mockHttpMessageHandler);
    }
    
    private TestableRagFlowService CreateService(string responseContent, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var httpClient = CreateMockHttpClient(responseContent, statusCode);
        return new TestableRagFlowService(httpClient, _testBaseUrl, _testApiKey);
    }
    
    #region Dataset Tests
    
    [Fact]
    public async Task CreateDatasetAsync_ShouldReturnCreatedDataset()
    {
        // Arrange
        var newDataset = new Dataset { Id = "new-dataset-id", Name = "New Dataset" };
        var response = new ApiResponse<Dataset> { Code = 0, Message = "Success", Data = newDataset };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestCreateDatasetAsync("New Dataset", "Test description");
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("new-dataset-id", result.Id);
        Assert.Equal("New Dataset", result.Name);
    }
    
    [Fact]
    public async Task ListDatasetsAsync_ShouldReturnDatasetList()
    {
        // Arrange
        var datasets = new List<Dataset>
        {
            new Dataset { Id = "dataset-1", Name = "Dataset 1" },
            new Dataset { Id = "dataset-2", Name = "Dataset 2" }
        };
        var response = new ApiResponse<List<Dataset>> { Code = 0, Data = datasets };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestListDatasetsAsync();
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("dataset-1", result[0].Id);
        Assert.Equal("dataset-2", result[1].Id);
    }
    
    [Fact]
    public async Task DeleteDatasetsAsync_ShouldReturnSuccess()
    {
        // Arrange
        var response = new ApiResponse<SuccessResponse> { Code = 0, Data = new SuccessResponse { Success = true } };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestDeleteDatasetsAsync(new List<string> { "dataset-1" });
        
        // Assert
        Assert.True(result);
    }
    
    #endregion
    
    #region Document Tests
    
    [Fact]
    public async Task ListDocumentsAsync_ShouldReturnDocumentList()
    {
        // Arrange
        var documents = new List<Document>
        {
            new Document { Id = "doc-1", Name = "document1.pdf" },
            new Document { Id = "doc-2", Name = "document2.pdf" }
        };
        // 文档列表 API 返回的是 { "code": 0, "data": { "docs": [...], "total": N } } 格式
        var docsData = new DocumentsListData { Docs = documents, Total = 2 };
        var response = new DocumentsListResponse { Code = 0, Data = docsData };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestListDocumentsAsync("dataset-123");
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("doc-1", result[0].Id);
    }
    
    [Fact]
    public async Task DeleteDocumentsAsync_ShouldReturnSuccess()
    {
        // Arrange
        var response = new ApiResponse<SuccessResponse> { Code = 0, Data = new SuccessResponse { Success = true } };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestDeleteDocumentsAsync("dataset-123", new List<string> { "doc-1" });
        
        // Assert
        Assert.True(result);
    }
    
    #endregion
    
    #region Retrieval Tests
    
    [Fact]
    public async Task RetrieveAsync_ShouldReturnRetrievalResults()
    {
        // Arrange
        var retrievalResult = new RetrievalResult
        {
            Chunks = new List<RetrievalChunk>
            {
                new RetrievalChunk { Id = "chunk-1", Content = "Result 1", Similarity = 0.9 }
            },
            DocAggs = new List<DocAgg>(),
            Total = 1
        };
        var response = new ApiResponse<RetrievalResult> { Code = 0, Data = retrievalResult };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestRetrieveAsync("test question");
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Total);
        Assert.Single(result.Chunks);
        Assert.Equal("Result 1", result.Chunks[0].Content);
    }
    
    #endregion
    
    #region Chat Tests
    
    [Fact]
    public async Task ListChatsAsync_ShouldReturnChatList()
    {
        // Arrange
        var chats = new List<Chat>
        {
            new Chat { Id = "chat-1", Name = "Chat Assistant 1" },
            new Chat { Id = "chat-2", Name = "Chat Assistant 2" }
        };
        var response = new ApiResponse<List<Chat>> { Code = 0, Data = chats };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestListChatsAsync();
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("chat-1", result[0].Id);
    }
    
    [Fact]
    public async Task CreateChatAsync_ShouldReturnCreatedChat()
    {
        // Arrange
        var newChat = new Chat { Id = "new-chat-id", Name = "New Chat" };
        var response = new ApiResponse<Chat> { Code = 0, Data = newChat };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestCreateChatAsync("New Chat", new List<string> { "dataset-1" });
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("new-chat-id", result.Id);
        Assert.Equal("New Chat", result.Name);
    }
    
    [Fact]
    public async Task DeleteChatsAsync_ShouldReturnSuccess()
    {
        // Arrange
        var response = new ApiResponse<SuccessResponse> { Code = 0, Data = new SuccessResponse { Success = true } };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act
        var result = await service.TestDeleteChatsAsync(new List<string> { "chat-1" });
        
        // Assert
        Assert.True(result);
    }
    
    #endregion
    
    #region Error Handling Tests
    
    [Fact]
    public async Task CreateDatasetAsync_ShouldThrowRagFlowException_WhenApiReturnsError()
    {
        // Arrange
        var response = new ApiResponse<Dataset> { Code = 1001, Message = "Dataset already exists" };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<RagFlowException>(
            () => service.TestCreateDatasetAsync("Existing Dataset")
        );
        Assert.Equal(1001, exception.Code);
        Assert.Equal("Dataset already exists", exception.Message);
    }
    
    [Fact]
    public async Task ListDatasetsAsync_ShouldThrowRagFlowException_WhenUnauthorized()
    {
        // Arrange
        var response = new ApiResponse<List<Dataset>> { Code = 401, Message = "Invalid API Key" };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<RagFlowException>(
            () => service.TestListDatasetsAsync()
        );
        Assert.Equal(401, exception.Code);
        Assert.Equal("Invalid API Key", exception.Message);
    }
    
    [Fact]
    public async Task RetrieveAsync_ShouldThrowRagFlowException_WhenServerError()
    {
        // Arrange
        var response = new ApiResponse<RetrievalResult> { Code = 500, Message = "Internal Server Error" };
        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
        
        var service = CreateService(responseJson);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<RagFlowException>(
            () => service.TestRetrieveAsync("test")
        );
        Assert.Equal(500, exception.Code);
    }
    
    #endregion
    
    #region Helper Test Class
    
    private class TestableRagFlowService : RagFlowService
    {
        public TestableRagFlowService(HttpClient httpClient, string baseUrl, string apiKey)
            : base(httpClient, baseUrl, apiKey)
        {
        }
        
        public Task<Dataset> TestCreateDatasetAsync(string name, string? description = null) =>
            CreateDatasetAsync(name, description, cancellationToken: CancellationToken.None);
        
        public Task<List<Dataset>> TestListDatasetsAsync() =>
            ListDatasetsAsync(cancellationToken: CancellationToken.None);
        
        public Task<bool?> TestDeleteDatasetsAsync(List<string> ids) =>
            DeleteDatasetsAsync(ids, CancellationToken.None);
        
        public Task<List<Document>> TestListDocumentsAsync(string datasetId) =>
            ListDocumentsAsync(datasetId, cancellationToken: CancellationToken.None);
        
        public Task<bool> TestDeleteDocumentsAsync(string datasetId, List<string> ids) =>
            DeleteDocumentsAsync(datasetId, ids, CancellationToken.None);
        
        public Task<RetrievalResult> TestRetrieveAsync(string question) =>
            RetrieveAsync(question, cancellationToken: CancellationToken.None);
        
        public Task<List<Chat>> TestListChatsAsync() =>
            ListChatsAsync(cancellationToken: CancellationToken.None);
        
        public Task<Chat> TestCreateChatAsync(string name, List<string> datasetIds) =>
            CreateChatAsync(name, datasetIds, cancellationToken: CancellationToken.None);
        
        public Task<bool> TestDeleteChatsAsync(List<string> ids) =>
            DeleteChatsAsync(ids, CancellationToken.None);
    }
    
    #endregion
}
