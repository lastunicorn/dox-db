using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsFileTests;

public sealed class SingleDocumentFileTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public SingleDocumentFileTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OneDocumentFile_RecognizesCorrectCounts()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-john-doe.customer.json");

        // Act
        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().ContainSingle();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OneDocumentFile_FileIsRecognizedAsDocument()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-john-doe.customer.json");

        // Act
        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);

        // Assert
        DoxFile doxFile = doxRootDirectory.ChildDocumentFiles[0];
        doxFile.Should().NotBeNull();
        doxFile.IsDoxDocument.Should().BeTrue();
        doxFile.IsDataFile.Should().BeFalse();
    }

    [Fact]
    public void Create_OneDocumentFile_DocumentTypeIsParsedCorrectly()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-john-doe.customer.json");

        // Act
        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);

        // Assert
        DoxFile doxFile = doxRootDirectory.ChildDocumentFiles[0];
        doxFile.DocumentType.Should().Be("customer");
    }

    [Fact]
    public void Create_OneDocumentFile_ParentIsNull()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-john-doe.customer.json");

        // Act
        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);

        // Assert
        DoxFile doxFile = doxRootDirectory.ChildDocumentFiles[0];
        doxFile.Parent.Should().BeNull();
    }
}
