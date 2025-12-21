using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class DocumentWithTwoChildren : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly TestDatabase testDatabase;

    public DocumentWithTwoChildren()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");

        temporaryDatabase.CreateSubdirectory("john/123");
        temporaryDatabase.CreateTextFile("123.order.json", "john/123");

        temporaryDatabase.CreateSubdirectory("john/124");
        temporaryDatabase.CreateTextFile("124.order.json", "john/124");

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
    public void RootDocumentHasTwoChildren()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Children.Should().HaveCount(2);
    }

    [Fact]
    public void AllChildrenHaveCorrectType()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Children.Should().AllSatisfy(x =>
            x.Type.Should().Be("order"));
    }

    [Fact]
    public void AllChildrenHaveParentSet()
    {
        DoxDocument parentDocument = testDatabase.RootDocument.Children[0];

        parentDocument.Children.Should().AllSatisfy(x =>
            x.Parent.Should().BeSameAs(parentDocument));
    }

    [Fact]
    public void AllChildrenHaveNoChildren()
    {
        DoxDocument document = testDatabase.RootDocument.Children[0];

        document.Children.Should().AllSatisfy(x =>
            x.Children.Should().BeEmpty());
    }

    [Fact]
    public void FirstChildHasCorrectName()
    {
        DoxDocument firstChild = testDatabase.RootDocument.Children[0].Children[0];

        firstChild.Name.Should().Be("123");
    }

    [Fact]
    public void SecondChildHasCorrectName()
    {
        DoxDocument secondChild = testDatabase.RootDocument.Children[0].Children[1];

        secondChild.Name.Should().Be("124");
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
