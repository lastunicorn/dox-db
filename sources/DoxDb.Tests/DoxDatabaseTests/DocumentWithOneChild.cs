using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxDatabaseTests;

public sealed class DocumentWithOneChild : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDatabase doxDatabase;

    public DocumentWithOneChild()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");

        doxDatabase = new DoxDatabase(temporaryDatabase.RootPath);

        // Act
        doxDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasOneRootDocument()
    {
        doxDatabase.Documents.Should().ContainSingle();
    }

    [Fact]
    public void RootDocumentHasCorrectType()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Type.Should().Be("customer");
    }

    [Fact]
    public void RootDocumentHasCorrectName()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Name.Should().Be("john");
    }

    [Fact]
    public void RootDocumentHasNoParent()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Parent.Should().BeNull();
    }

    [Fact]
    public void RootDocumentHasOneChild()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Children.Should().ContainSingle();
    }

    [Fact]
    public void ChildDocumentHasCorrectType()
    {
        DoxDocument childDocument = doxDatabase.Documents[0].Children[0];

        childDocument.Type.Should().Be("order");
    }

    [Fact]
    public void ChildDocumentHasCorrectName()
    {
        DoxDocument childDocument = doxDatabase.Documents[0].Children[0];

        childDocument.Name.Should().Be("123");
    }

    [Fact]
    public void ChildDocumentHasParentSet()
    {
        DoxDocument parentDocument = doxDatabase.Documents[0];
        DoxDocument childDocument = parentDocument.Children[0];

        childDocument.Parent.Should().BeSameAs(parentDocument);
    }

    [Fact]
    public void ChildDocumentHasNoChildren()
    {
        DoxDocument childDocument = doxDatabase.Documents[0].Children[0];

        childDocument.Children.Should().BeEmpty();
    }
}
