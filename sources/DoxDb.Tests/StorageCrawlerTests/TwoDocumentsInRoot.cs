using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class TwoDocumentsInRoot : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly StorageCrawler storageCrawler;

    public TwoDocumentsInRoot()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        temporaryDatabase.CreateSubdirectory("customer-jane");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane");

        storageCrawler = new StorageCrawler(temporaryDatabase.RootPath);

        // Act
        storageCrawler.Run();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasTwoDocuments()
    {
        storageCrawler.Documents.Should().HaveCount(2);
    }

    [Fact]
    public void AllDocumentsHaveCorrectType()
    {
        storageCrawler.Documents.Should().AllSatisfy(x =>
            x.Type.Should().Be("customer"));
    }

    [Fact]
    public void AllDocumentsHaveNoParent()
    {
        storageCrawler.Documents.Should().AllSatisfy(x =>
            x.Parent.Should().BeNull());
    }

    [Fact]
    public void AllDocumentsHaveNoChildren()
    {
        storageCrawler.Documents.Should().AllSatisfy(x =>
            x.Children.Should().BeEmpty());
    }

    [Fact]
    public void FirstDocumentHasCorrectName()
    {
        storageCrawler.Documents.Should().Contain(x => x.Name == "john");
    }

    [Fact]
    public void SecondDocumentHasCorrectName()
    {
        storageCrawler.Documents.Should().Contain(x => x.Name == "jane");
    }
}
