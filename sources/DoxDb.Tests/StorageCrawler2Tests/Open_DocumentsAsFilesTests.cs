using DustInTheWind.DoxDb.New;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawler2Tests;

public sealed class Open_DocumentsAsFilesTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public Open_DocumentsAsFilesTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Open_OneDocumentFileInRoot_RecognizesDocument()
    {
        // Arrange
        temporaryDatabase.CreateDocumentFile("dox-customer-john-doe.json");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Documents;

        // Assert
        result.Should().ContainSingle();
        result[0].TypeId.Should().Be("customer-john-doe");
        result[0].Directories.Should().BeEmpty();
        result[0].Parent.Should().BeNull();
    }

    [Fact]
    public void Open_MultipleDocumentFilesInRoot_RecognizesAllDocuments()
    {
        // Arrange
        temporaryDatabase.CreateDocumentFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateDocumentFile("dox-customer-jane-smith.json");
        temporaryDatabase.CreateDocumentFile("dox-order-12345.json");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Documents;

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain(d => d.TypeId == "customer-john-doe");
        result.Should().Contain(d => d.TypeId == "customer-jane-smith");
        result.Should().Contain(d => d.TypeId == "order-12345");
        result.Should().OnlyContain(d => d.Directories.Count == 0 && d.Parent == null);
    }

    [Fact]
    public void Open_DocumentFilesWithDifferentTypes_CorrectlyIdentifiesAndCategorizesEach()
    {
        // Arrange
        temporaryDatabase.CreateDocumentFile("dox-invoice-2024-001.json");
        temporaryDatabase.CreateDocumentFile("dox-receipt-2024-002.json");
        temporaryDatabase.CreateDocumentFile("dox-contract-lease-agreement.json");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Documents;

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain(d => d.TypeId == "invoice-2024-001");
        result.Should().Contain(d => d.TypeId == "receipt-2024-002");
        result.Should().Contain(d => d.TypeId == "contract-lease-agreement");
        result.Should().OnlyContain(d => d.Directories.Count == 0 && d.Parent == null);
    }

    [Fact]
    public void Open_MixedDocumentFilesAndDirectories_RecognizesBothSeparately()
    {
        // Arrange
        temporaryDatabase.CreateDocumentFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateSubdirectory("customer-jane-smith");
        temporaryDatabase.CreateDocumentFile("dox-data.json", "customer-jane-smith");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Documents;

        // Assert
        result.Should().HaveCount(2);

        DocumentMetadata johnDoe = result.FirstOrDefault(d => d.TypeId == "customer-john-doe");
        johnDoe.Should().NotBeNull();
        johnDoe.Directories.Should().BeEmpty();
        johnDoe.Parent.Should().BeNull();

        DocumentMetadata janeSmith = result.FirstOrDefault(d => d.TypeId == "data");
        janeSmith.Should().NotBeNull();
        janeSmith.Directories.Should().ContainSingle().Which.Should().Be("customer-jane-smith");
        janeSmith.Parent.Should().BeNull();
    }
}
