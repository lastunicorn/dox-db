using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxDatabaseTests;

public sealed class TwoDocumentsWithOneChildEach : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDatabase doxDatabase;

    public TwoDocumentsWithOneChildEach()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");

        temporaryDatabase.CreateSubdirectory("customer-jane");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane");

        temporaryDatabase.CreateSubdirectory("customer-jane/order-456");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane/order-456");

        doxDatabase = new DoxDatabase(temporaryDatabase.RootPath);

        // Act
        doxDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasTwoRootDocuments()
    {
        doxDatabase.Documents.Should().HaveCount(2);
    }

    [Fact]
    public void AllRootDocumentsHaveCorrectType()
    {
        doxDatabase.Documents.Should().AllSatisfy(x =>
            x.Type.Should().Be("customer"));
    }

    [Fact]
    public void AllRootDocumentsHaveNoParent()
    {
        doxDatabase.Documents.Should().AllSatisfy(x =>
            x.Parent.Should().BeNull());
    }

    [Fact]
    public void AllRootDocumentsHaveOneChild()
    {
        doxDatabase.Documents.Should().AllSatisfy(x =>
            x.Children.Should().ContainSingle());
    }

    [Fact]
    public void FirstDocumentHasCorrectName()
    {
        DoxDocument johnDocument = doxDatabase.Documents.Single(x => x.Name == "john");

        johnDocument.Should().NotBeNull();
    }

    [Fact]
    public void SecondDocumentHasCorrectName()
    {
        DoxDocument janeDocument = doxDatabase.Documents.Single(x => x.Name == "jane");

        janeDocument.Should().NotBeNull();
    }

    [Fact]
    public void FirstDocumentChildHasCorrectType()
    {
        DoxDocument johnDocument = doxDatabase.Documents.Single(x => x.Name == "john");
        DoxDocument childDocument = johnDocument.Children[0];

        childDocument.Type.Should().Be("order");
    }

    [Fact]
    public void FirstDocumentChildHasCorrectName()
    {
        DoxDocument johnDocument = doxDatabase.Documents.Single(x => x.Name == "john");
        DoxDocument childDocument = johnDocument.Children[0];

        childDocument.Name.Should().Be("123");
    }

    [Fact]
    public void FirstDocumentChildHasParentSet()
    {
        DoxDocument johnDocument = doxDatabase.Documents.Single(x => x.Name == "john");
        DoxDocument childDocument = johnDocument.Children[0];

        childDocument.Parent.Should().BeSameAs(johnDocument);
    }

    [Fact]
    public void SecondDocumentChildHasCorrectType()
    {
        DoxDocument janeDocument = doxDatabase.Documents.Single(x => x.Name == "jane");
        DoxDocument childDocument = janeDocument.Children[0];

        childDocument.Type.Should().Be("order");
    }

    [Fact]
    public void SecondDocumentChildHasCorrectName()
    {
        DoxDocument janeDocument = doxDatabase.Documents.Single(x => x.Name == "jane");
        DoxDocument childDocument = janeDocument.Children[0];

        childDocument.Name.Should().Be("456");
    }

    [Fact]
    public void SecondDocumentChildHasParentSet()
    {
        DoxDocument janeDocument = doxDatabase.Documents.Single(x => x.Name == "jane");
        DoxDocument childDocument = janeDocument.Children[0];

        childDocument.Parent.Should().BeSameAs(janeDocument);
    }

    [Fact]
    public void AllChildrenHaveNoChildren()
    {
        doxDatabase.Documents.Should().AllSatisfy(doc =>
            doc.Children.Should().AllSatisfy(child =>
                child.Children.Should().BeEmpty()));
    }
}
