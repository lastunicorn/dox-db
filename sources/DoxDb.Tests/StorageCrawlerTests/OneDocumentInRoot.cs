using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class OneDocumentInRoot : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly StorageCrawler storageCrawler;

    public OneDocumentInRoot()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        storageCrawler = new StorageCrawler(temporaryDatabase.RootPath);

        // Act
        storageCrawler.Run();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasOneDocument()
    {
        storageCrawler.Documents.Should().ContainSingle();
    }

    [Fact]
    public void DocumentHasCorrectType()
    {
        DoxDocument document = storageCrawler.Documents[0];

        document.Type.Should().Be("customer");
    }

    [Fact]
    public void DocumentHasCorrectName()
    {
        DoxDocument document = storageCrawler.Documents[0];

        document.Name.Should().Be("john");
    }

    [Fact]
    public void DocumentHasNoParent()
    {
        DoxDocument document = storageCrawler.Documents[0];

        document.Parent.Should().BeNull();
    }

    [Fact]
    public void DocumentHasNoChildren()
    {
        DoxDocument document = storageCrawler.Documents[0];

        document.Children.Should().BeEmpty();
    }
}
