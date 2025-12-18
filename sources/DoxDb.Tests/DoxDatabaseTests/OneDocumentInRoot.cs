using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxDatabaseTests;

public sealed class OneDocumentInRoot : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDatabase doxDatabase;

    public OneDocumentInRoot()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        doxDatabase = new DoxDatabase(temporaryDatabase.RootPath);

        // Act
        doxDatabase.Open();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void HasOneDocument()
    {
        doxDatabase.Documents.Should().ContainSingle();
    }

    [Fact]
    public void DocumentHasCorrectType()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Type.Should().Be("customer");
    }

    [Fact]
    public void DocumentHasCorrectName()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Name.Should().Be("john");
    }

    [Fact]
    public void DocumentHasNoParent()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Parent.Should().BeNull();
    }

    [Fact]
    public void DocumentHasNoChildren()
    {
        DoxDocument document = doxDatabase.Documents[0];

        document.Children.Should().BeEmpty();
    }
}
