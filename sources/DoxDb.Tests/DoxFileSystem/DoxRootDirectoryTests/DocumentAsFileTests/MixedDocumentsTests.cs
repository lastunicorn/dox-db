using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsFileTests;

public sealed class MixedDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public MixedDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateSubdirectory("customer-jane-smith");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane-smith");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.DocumentFiles.Should().HaveCount(1);
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.DocumentDirectories.Should().HaveCount(1);
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_DocumentFileHasCorrectProperties()
    {
        // Assert
        DoxFile johnDoe = doxRootDirectory.DocumentFiles[0];
        johnDoe.Should().NotBeNull();
        johnDoe.IsDoxDocument.Should().BeTrue();
        johnDoe.IsDoxData.Should().BeFalse();
        johnDoe.DocumentType.Should().Be("customer");
        johnDoe.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_DocumentDirectoryHasCorrectProperties()
    {
        // Assert
        DoxDirectory janeSmith = doxRootDirectory.DocumentDirectories[0];
        janeSmith.Should().NotBeNull();
        janeSmith.DirectoryType.Should().Be(DoxDirectoryType.Document);
        janeSmith.DocumentType.Should().Be("customer");
        janeSmith.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MixedDocumentFileAndDirectory_DocumentDirectoryIsEmpty()
    {
        // Assert
        DoxDirectory janeSmith = doxRootDirectory.DocumentDirectories[0];
        janeSmith.DocumentFiles.Should().BeEmpty();
        janeSmith.AttachmentFiles.Should().BeEmpty();
        janeSmith.OrphanFiles.Should().BeEmpty();
        janeSmith.DocumentDirectories.Should().BeEmpty();
        janeSmith.LabelDirectories.Should().BeEmpty();
    }
}
