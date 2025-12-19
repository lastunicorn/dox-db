using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.AttachmentTests;

public sealed class OneAttachmentTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public OneAttachmentTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");

        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        temporaryDatabase.CreateTextFile("file1.xml", "customer-john");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DocumentWithOneAttachment_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithOneAttachment_DocumentHasCorrectType()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.Should().NotBeNull();
        documentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        documentDirectory.DocumentType.Should().Be("customer");
        documentDirectory.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_DocumentWithOneAttachment_DocumentContainsOneAttachment()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().ContainSingle();
        documentDirectory.ChildDocumentDirectories.Should().BeEmpty();
        documentDirectory.ChildDocumentFiles.Should().BeEmpty();
        documentDirectory.OrphanFiles.Should().BeEmpty();
        documentDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithOneAttachment_AttachmentHasCorrectProperties()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        DoxFile attachmentFile = documentDirectory.AttachmentFiles[0];

        attachmentFile.Should().NotBeNull();
        attachmentFile.IsDoxDocument.Should().BeFalse();
        attachmentFile.IsDoxData.Should().BeFalse();
        attachmentFile.Parent.Should().BeSameAs(documentDirectory);
    }
}
