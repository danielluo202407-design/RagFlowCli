using Xunit;
using RagFlowCli.Models;

namespace RagFlowCli.Tests;

public class ModelTests
{
    [Fact]
    public void ApiResponse_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var response = new ApiResponse<List<Dataset>>();
        
        // Assert
        Assert.Equal(0, response.Code);
        Assert.Null(response.Message);
        Assert.Null(response.Data);
    }
    
    [Fact]
    public void Dataset_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var dataset = new Dataset();
        
        // Assert
        Assert.Equal(string.Empty, dataset.Id);
        Assert.Equal(string.Empty, dataset.Name);
        Assert.Equal("naive", dataset.ChunkMethod);
        Assert.Equal("me", dataset.Permission);
        Assert.Equal(0, dataset.ChunkCount);
        Assert.Equal(0, dataset.DocumentCount);
    }
    
    [Fact]
    public void Document_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var document = new Document();
        
        // Assert
        Assert.Equal(string.Empty, document.Id);
        Assert.Equal(string.Empty, document.Name);
        Assert.Equal(string.Empty, document.Location);
        Assert.Equal("naive", document.ChunkMethod);
        Assert.Equal("UNSTART", document.Run);
        Assert.Equal(0, document.TokenCount);
        Assert.Equal(0, document.ChunkCount);
    }
    
    [Fact]
    public void Chunk_ShouldInitializeWithEmptyCollections()
    {
        // Arrange & Act
        var chunk = new Chunk();
        
        // Assert
        Assert.Equal(string.Empty, chunk.Id);
        Assert.Equal(string.Empty, chunk.Content);
        Assert.Empty(chunk.ImportantKeywords);
        Assert.Empty(chunk.Questions);
        Assert.True(chunk.Available);
    }
    
    [Fact]
    public void Chat_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var chat = new Chat();
        
        // Assert
        Assert.Equal(string.Empty, chat.Id);
        Assert.Equal(string.Empty, chat.Name);
        Assert.Empty(chat.DatasetIds);
    }
    
    [Fact]
    public void ParserConfig_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var config = new ParserConfig();
        
        // Assert
        Assert.Equal(512, config.ChunkTokenNum);
        Assert.Equal("\n", config.Delimiter);
        Assert.False(config.Html4Excel);
        Assert.Equal("DeepDOC", config.LayoutRecognize);
        Assert.Equal(12, config.TaskPageSize);
    }
    
    [Fact]
    public void RetrievalChunk_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var chunk = new RetrievalChunk();
        
        // Assert
        Assert.Equal(string.Empty, chunk.Id);
        Assert.Equal(string.Empty, chunk.Content);
        Assert.Equal(string.Empty, chunk.DocumentName);
        Assert.Empty(chunk.ImportantKeywords);
    }
    
    [Fact]
    public void GraphNode_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var node = new GraphNode();
        
        // Assert
        Assert.Equal(string.Empty, node.Id);
        Assert.Equal(string.Empty, node.EntityType);
        Assert.Equal(string.Empty, node.EntityName);
        Assert.Empty(node.SourceId);
    }
    
    [Fact]
    public void GraphEdge_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var edge = new GraphEdge();
        
        // Assert
        Assert.Equal(string.Empty, edge.Source);
        Assert.Equal(string.Empty, edge.Target);
        Assert.Empty(edge.Keywords);
        Assert.Empty(edge.SourceId);
    }
}
