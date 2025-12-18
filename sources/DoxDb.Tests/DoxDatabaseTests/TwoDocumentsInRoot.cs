using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxDatabaseTests;

public sealed class TwoDocumentsInRoot : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDatabase doxDatabase;

    public TwoDocumentsInRoot()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        temporaryDatabase.CreateSubdirectory("customer-jane");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane");

        doxDatabase = new DoxDatabase(temporaryDatabase.RootPath);

        // Act
        doxDatabase.Load();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasTwoDocuments()
    {
        doxDatabase.Documents.Should().HaveCount(2);
    }

    [Fact]
    public void AllDocumentsHaveCorrectType()
    {
        doxDatabase.Documents.Should().AllSatisfy(x =>
            x.Type.Should().Be("customer"));
    }

    [Fact]
    public void AllDocumentsHaveNoParent()
    {
        doxDatabase.Documents.Should().AllSatisfy(x =>
            x.Parent.Should().BeNull());
    }

    [Fact]
    public void AllDocumentsHaveNoChildren()
    {
        doxDatabase.Documents.Should().AllSatisfy(x =>
            x.Children.Should().BeEmpty());
    }

    [Fact]
    public void FirstDocumentHasCorrectName()
    {
        doxDatabase.Documents.Should().Contain(x => x.Name == "john");
    }

    [Fact]
    public void SecondDocumentHasCorrectName()
    {
        doxDatabase.Documents.Should().Contain(x => x.Name == "jane");
    }
}
