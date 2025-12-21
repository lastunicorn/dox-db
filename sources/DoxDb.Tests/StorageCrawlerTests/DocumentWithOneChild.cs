using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class DocumentWithOneChild : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly TestDatabase testDatabase;

    public DocumentWithOneChild()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");

        temporaryDatabase.CreateSubdirectory("john/123");
        temporaryDatabase.CreateTextFile("123.order.json", "john/123");

        testDatabase = new TestDatabase(temporaryDatabase.RootPath);

        // Act
        testDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasOneRootDocument()
    {
        testDatabase.RootDocument.Children.Should().ContainSingle();
    }

    [Fact]
    public void RootDocumentHasCorrectType()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Type.Should().Be("customer");
    }

    [Fact]
    public void RootDocumentHasCorrectName()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Name.Should().Be("john");
    }

    [Fact]
    public void RootDocumentHasNoParent()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Parent.Should().NotBeNull();
    }

    [Fact]
    public void RootDocumentHasOneChild()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Children.Should().ContainSingle();
    }

    [Fact]
    public void ChildDocumentHasCorrectType()
    {
        DoxDocument childDocument = testDatabase.RootDocument.Children[0].Children[0];

        childDocument.Type.Should().Be("order");
    }

    [Fact]
    public void ChildDocumentHasCorrectName()
    {
        DoxDocument childDocument = testDatabase.RootDocument.Children[0].Children[0];

        childDocument.Name.Should().Be("123");
    }

    [Fact]
    public void ChildDocumentHasParentSet()
    {
        DoxDocument parentDocument = testDatabase.RootDocument.Children[0];
        DoxDocument childDocument = parentDocument.Children[0];

        childDocument.Parent.Should().BeSameAs(parentDocument);
    }

    [Fact]
    public void ChildDocumentHasNoChildren()
    {
        DoxDocument childDocument = testDatabase.RootDocument.Children[0].Children[0];

        childDocument.Children.Should().BeEmpty();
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
