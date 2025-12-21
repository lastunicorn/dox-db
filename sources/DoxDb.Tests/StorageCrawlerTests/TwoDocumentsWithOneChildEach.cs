using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class TwoDocumentsWithOneChildEach : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly TestDatabase testDatabase;

    public TwoDocumentsWithOneChildEach()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");

        temporaryDatabase.CreateSubdirectory("john/123");
        temporaryDatabase.CreateTextFile("123.order.json", "john/123");

        temporaryDatabase.CreateSubdirectory("jane");
        temporaryDatabase.CreateTextFile("jane.customer.json", "jane");

        temporaryDatabase.CreateSubdirectory("jane/456");
        temporaryDatabase.CreateTextFile("456.order.json", "jane/456");

        testDatabase = new TestDatabase(temporaryDatabase.RootPath);

        // Act
        testDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasTwoRootDocuments()
    {
        testDatabase.RootDocument.Children.Should().HaveCount(2);
    }

    [Fact]
    public void AllRootDocumentsHaveCorrectType()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(x =>
            x.Type.Should().Be("customer"));
    }

    [Fact]
    public void AllRootDocumentsHaveNoParent()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(x =>
            x.Parent.Should().NotBeNull());
    }

    [Fact]
    public void AllRootDocumentsHaveOneChild()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(x =>
            x.Children.Should().ContainSingle());
    }

    [Fact]
    public void FirstDocumentHasCorrectName()
    {
        DoxDocument johnDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "john");

        johnDocument.Should().NotBeNull();
    }

    [Fact]
    public void SecondDocumentHasCorrectName()
    {
        DoxDocument janeDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "jane");

        janeDocument.Should().NotBeNull();
    }

    [Fact]
    public void FirstDocumentChildHasCorrectType()
    {
        DoxDocument johnDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "john");
        DoxDocument childDocument = johnDocument.Children[0];

        childDocument.Type.Should().Be("order");
    }

    [Fact]
    public void FirstDocumentChildHasCorrectName()
    {
        DoxDocument johnDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "john");
        DoxDocument childDocument = johnDocument.Children[0];

        childDocument.Name.Should().Be("123");
    }

    [Fact]
    public void FirstDocumentChildHasParentSet()
    {
        DoxDocument johnDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "john");
        DoxDocument childDocument = johnDocument.Children[0];

        childDocument.Parent.Should().BeSameAs(johnDocument);
    }

    [Fact]
    public void SecondDocumentChildHasCorrectType()
    {
        DoxDocument janeDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "jane");
        DoxDocument childDocument = janeDocument.Children[0];

        childDocument.Type.Should().Be("order");
    }

    [Fact]
    public void SecondDocumentChildHasCorrectName()
    {
        DoxDocument janeDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "jane");
        DoxDocument childDocument = janeDocument.Children[0];

        childDocument.Name.Should().Be("456");
    }

    [Fact]
    public void SecondDocumentChildHasParentSet()
    {
        DoxDocument janeDocument = testDatabase.RootDocument.Children.Single(x => x.Name == "jane");
        DoxDocument childDocument = janeDocument.Children[0];

        childDocument.Parent.Should().BeSameAs(janeDocument);
    }

    [Fact]
    public void AllChildrenHaveNoChildren()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(doc =>
            doc.Children.Should().AllSatisfy(child =>
                child.Children.Should().BeEmpty()));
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
