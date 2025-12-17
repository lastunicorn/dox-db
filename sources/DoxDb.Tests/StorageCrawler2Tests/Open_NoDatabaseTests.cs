using DustInTheWind.DoxDb.New;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawler2Tests;

public sealed class Open_NoDatabaseTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public Open_NoDatabaseTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Open_NoRootDirectory_ReturnsEmptyCollection()
    {
        // Arrange
        string directoryName = Guid.NewGuid().ToString();
        string nonExistentPath = Path.Combine(Path.GetTempPath(), directoryName);
        StorageCrawler crawler = new(nonExistentPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Documents;

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public void Open_EmptyDatabase_ReturnsEmptyCollection()
    {
        // Arrange
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Documents;

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}
