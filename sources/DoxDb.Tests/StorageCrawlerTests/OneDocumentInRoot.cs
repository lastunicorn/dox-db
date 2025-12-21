using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class OneDocumentInRoot : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly TestDatabase testDatabase;

    public OneDocumentInRoot()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");

        testDatabase = new TestDatabase(temporaryDatabase.RootPath);

        // Act
        testDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasOneDocument()
    {
        testDatabase.RootDocument.Children.Should().ContainSingle();
    }

    [Fact]
    public void DocumentHasCorrectType()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Type.Should().Be("customer");
    }

    [Fact]
    public void DocumentHasCorrectName()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Name.Should().Be("john");
    }

    [Fact]
    public void DocumentHasNoParent()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Parent.Should().NotBeNull();
    }

    [Fact]
    public void DocumentHasNoChildren()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Children.Should().BeEmpty();
    }

    private class TestDatabase : DoxDatabase
    {
        public TestDatabase(string rootPath)
            : base(rootPath)
        {
        }

        public new DoxRootDocument RootDocument => base.RootDocument;
    }
}
