using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BHS.BlockCypher.Configuration;
using BHS.BlockCypher.Services;
using Moq;
using FluentAssertions;

namespace BHS.Tests.Unit.BlockCypher.Services;

public class SimpleRetryTest
{
    [Fact]
    public async Task RetryService_ShouldWorkWithRealImplementation()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<RetryService>>();
        var optionsMock = new Mock<IOptions<RetryOptions>>();
        
        var retryOptions = new RetryOptions
        {
            MaxRetryAttempts = 3,
            BaseDelayMilliseconds = 50,
            MaxDelayMilliseconds = 200,
            BackoffMultiplier = 2.0,
            JitterMilliseconds = 10,
            CircuitBreakerFailureThreshold = 5,
            CircuitBreakerDurationSeconds = 30,
            TimeoutSeconds = 30
        };
        
        optionsMock.Setup(x => x.Value).Returns(retryOptions);
        var retryService = new RetryService(loggerMock.Object, optionsMock.Object);

        var attemptCount = 0;
        var operation = new Func<Task<string>>(() =>
        {
            attemptCount++;
            if (attemptCount < 3)
            {
                throw new HttpRequestException("Simulated network error");
            }
            return Task.FromResult("Success after retries");
        });

        // Act
        var result = await retryService.ExecuteWithRetryAsync(operation, "TestOperation");

        // Assert
        result.Should().Be("Success after retries");
        attemptCount.Should().Be(3);
    }

    [Fact]
    public async Task PollingService_ShouldWorkWithRealImplementation()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<PollingService>>();
        var retryServiceMock = new Mock<IRetryService>();
        var optionsMock = new Mock<IOptions<RetryOptions>>();
        
        var retryOptions = new RetryOptions
        {
            MaxRetryAttempts = 3,
            BaseDelayMilliseconds = 50,
            MaxDelayMilliseconds = 200,
            BackoffMultiplier = 2.0,
            JitterMilliseconds = 10,
            CircuitBreakerFailureThreshold = 5,
            CircuitBreakerDurationSeconds = 30,
            TimeoutSeconds = 30
        };
        
        optionsMock.Setup(x => x.Value).Returns(retryOptions);
        
        // Setup retry service to just execute the operation
        retryServiceMock.Setup(x => x.ExecuteWithRetryAsync(It.IsAny<Func<Task<int>>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Func<Task<int>> op, string name, CancellationToken ct) => op().Result);
        
        var pollingService = new PollingService(loggerMock.Object, retryServiceMock.Object, optionsMock.Object);

        var counter = 0;
        var operation = new Func<Task<int>>(() =>
        {
            counter++;
            return Task.FromResult(counter);
        });

        var condition = new Func<int, bool>(value => value >= 3);

        // Act
        var result = await pollingService.PollUntilConditionAsync(
            operation, 
            condition, 
            "TestOperation", 
            maxAttempts: 5, 
            delayMilliseconds: 10);

        // Assert
        result.Should().Be(3);
        counter.Should().Be(3);
    }
}
