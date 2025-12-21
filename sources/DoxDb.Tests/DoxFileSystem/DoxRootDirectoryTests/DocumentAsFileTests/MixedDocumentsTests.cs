using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsFileTests;

public sealed class MixedDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public MixedDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateTextFile("dox-john-doe.customer.json");
        temporaryDatabase.CreateSubdirectory("jane-smith");
        temporaryDatabase.CreateTextFile("jane-smith.customer.json", "jane-smith");

        // Act
        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().HaveCount(1);
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().HaveCount(1);
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_DocumentFileHasCorrectProperties()
    {
        // Assert
        DoxFile johnDoe = doxRootDirectory.ChildDocumentFiles[0];
        johnDoe.Should().NotBeNull();
        johnDoe.IsDoxDocument.Should().BeTrue();
        johnDoe.IsDataFile.Should().BeFalse();
        johnDoe.DocumentType.Should().Be("customer");
        johnDoe.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_DocumentDirectoryHasCorrectProperties()
    {
        // Assert
        DoxDirectory janeSmith = doxRootDirectory.ChildDocumentDirectories[0];
        janeSmith.Should().NotBeNull();
        janeSmith.DirectoryType.Should().Be(DoxDirectoryType.Document);
        janeSmith.DocumentType.Should().Be("customer");
        janeSmith.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_DocumentDirectoryIsEmpty()
    {
        // Assert
        DoxDirectory janeSmith = doxRootDirectory.ChildDocumentDirectories[0];
        janeSmith.ChildDocumentFiles.Should().BeEmpty();
        janeSmith.AttachmentFiles.Should().BeEmpty();
        janeSmith.OrphanFiles.Should().BeEmpty();
        janeSmith.ChildDocumentDirectories.Should().BeEmpty();
        janeSmith.LabelDirectories.Should().BeEmpty();
    }
}
