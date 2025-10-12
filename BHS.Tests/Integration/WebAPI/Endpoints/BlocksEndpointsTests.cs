using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using BHS.WebAPI;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.Json;

namespace BHS.Tests.Integration.WebAPI.Endpoints;

public class BlocksEndpointsTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public BlocksEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real database
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDatabase");
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetBlocks_WithValidRequest_ShouldReturnOk()
    {
        // Arrange
        await SeedTestDataAsync();

        // Act
        var response = await _client.GetAsync("/api/blocks?pageNumber=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(content);
        
        result.TryGetProperty("totalCount", out var totalCount).Should().BeTrue();
        result.TryGetProperty("pageNumber", out var pageNumber).Should().BeTrue();
        result.TryGetProperty("pagesCount", out var pagesCount).Should().BeTrue();
        result.TryGetProperty("result", out var blocks).Should().BeTrue();
        
        totalCount.GetInt32().Should().BeGreaterThan(0);
        pageNumber.GetInt32().Should().Be(1);
        blocks.GetArrayLength().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetAllBlocks_WithValidRequest_ShouldReturnOk()
    {
        // Arrange
        await SeedTestDataAsync();

        // Act
        var response = await _client.GetAsync("/api/blocks/all");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement[]>(content);
        
        result.Should().NotBeNull();
        result.Length.Should().BeGreaterThan(0);
    }

    private async Task SeedTestDataAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Clean existing data
        context.Blocks.RemoveRange(context.Blocks);
        await context.SaveChangesAsync();

        // Add test data
        var blocks = new List<BlockEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "bitcoin-block-1",
                Height = 800000,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle1",
                Timestamp = DateTime.UtcNow,
                Nonce = 12345,
                Size = 1000,
                TransactionCount = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "bitcoin-block-2",
                Height = 800001,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle2",
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "ethereum-block-1",
                Height = 18000000,
                BlockchainType = BlockchainType.Ethereum,
                MerkleRoot = "merkle3",
                Timestamp = DateTime.UtcNow.AddMinutes(5),
                Nonce = 12347,
                Size = 1200,
                TransactionCount = 7
            }
        };

        context.Blocks.AddRange(blocks);
        await context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _client?.Dispose();
    }
}
