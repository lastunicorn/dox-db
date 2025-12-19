using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsFileTests;

public sealed class MultipleDocumentFilesTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public MultipleDocumentFilesTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MultipleDocumentFiles_RecognizesCorrectCounts()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateTextFile("dox-customer-jane-smith.json");
        temporaryDatabase.CreateTextFile("dox-order-12345.json");

        // Act
        DoxRootDirectory doxRootDirectory = new(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().HaveCount(3);
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleDocumentFilesOfSameType_RecognizesAllDocuments()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateTextFile("dox-customer-jane-smith.json");

        // Act
        DoxRootDirectory doxRootDirectory = new(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().Contain(x => x.DocumentType == "customer" && x.DocumentName == "john-doe");
        doxRootDirectory.ChildDocumentFiles.Should().Contain(x => x.DocumentType == "customer" && x.DocumentName == "jane-smith");
    }

    [Fact]
    public void Create_MultipleDocumentFilesOfDifferentTypes_RecognizesAllDocuments()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateTextFile("dox-order-12345.json");

        // Act
        DoxRootDirectory doxRootDirectory = new(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().Contain(x => x.DocumentType == "customer" && x.DocumentName == "john-doe");
        doxRootDirectory.ChildDocumentFiles.Should().Contain(x => x.DocumentType == "order" && x.DocumentName == "12345");
    }
}
