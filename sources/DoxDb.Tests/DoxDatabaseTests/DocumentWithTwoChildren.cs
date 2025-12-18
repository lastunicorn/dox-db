using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxDatabaseTests;

public sealed class DocumentWithTwoChildren : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDatabase doxDatabase;

    public DocumentWithTwoChildren()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");

        temporaryDatabase.CreateSubdirectory("customer-john/order-124");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-124");

        doxDatabase = new DoxDatabase(temporaryDatabase.RootPath);

        // Act
        doxDatabase.Load();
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
    public void RootDocumentHasTwoChildren()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Children.Should().HaveCount(2);
    }

    [Fact]
    public void AllChildrenHaveCorrectType()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Children.Should().AllSatisfy(x =>
            x.Type.Should().Be("order"));
    }

    [Fact]
    public void AllChildrenHaveParentSet()
    {
        DoxDocument parentDocument = doxDatabase.Documents[0];

        parentDocument.Children.Should().AllSatisfy(x =>
            x.Parent.Should().BeSameAs(parentDocument));
    }

    [Fact]
    public void AllChildrenHaveNoChildren()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Children.Should().AllSatisfy(x =>
            x.Children.Should().BeEmpty());
    }

    [Fact]
    public void FirstChildHasCorrectName()
    {
        DoxDocument firstChild = doxDatabase.Documents[0].Children[0];

        firstChild.Name.Should().Be("123");
    }

    [Fact]
    public void SecondChildHasCorrectName()
    {
        DoxDocument secondChild = doxDatabase.Documents[0].Children[1];

        secondChild.Name.Should().Be("124");
    }
}
