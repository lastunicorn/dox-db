using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.StorageCrawlerTests;

public sealed class TwoDocumentsInRoot : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly TestDatabase testDatabase;

    public TwoDocumentsInRoot()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");

        temporaryDatabase.CreateSubdirectory("jane");
        temporaryDatabase.CreateTextFile("jane.customer.json", "jane");

        testDatabase = new TestDatabase(temporaryDatabase.RootPath);

        // Act
        testDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasTwoDocuments()
    {
        testDatabase.RootDocument.Children.Should().HaveCount(2);
    }

    [Fact]
    public void AllDocumentsHaveCorrectType()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(x =>
            x.Type.Should().Be("customer"));
    }

    [Fact]
    public void AllDocumentsHaveNoParent()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(x =>
            x.Parent.Should().NotBeNull());
    }

    [Fact]
    public void AllDocumentsHaveNoChildren()
    {
        testDatabase.RootDocument.Children.Should().AllSatisfy(x =>
            x.Children.Should().BeEmpty());
    }

    [Fact]
    public void FirstDocumentHasCorrectName()
    {
        testDatabase.RootDocument.Children.Should().Contain(x => x.Name == "john");
    }

    [Fact]
    public void SecondDocumentHasCorrectName()
    {
        testDatabase.RootDocument.Children.Should().Contain(x => x.Name == "jane");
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
