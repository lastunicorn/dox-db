using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class LabelWithMixedContentTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public LabelWithMixedContentTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("archive");

        temporaryDatabase.CreateTextFile("dox-customer-old.json", "archive");

        temporaryDatabase.CreateSubdirectory("archive/customer-active");
        temporaryDatabase.CreateTextFile("dox-data.json", "archive/customer-active");

        temporaryDatabase.CreateSubdirectory("archive/legacy");
        temporaryDatabase.CreateTextFile("old-file.txt", "archive/legacy");

        temporaryDatabase.CreateTextFile("readme.txt", "archive");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_LabelWithMixedContent_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.LabelDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_LabelWithMixedContent_LabelHasCorrectType()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];

        archiveLabel.Should().NotBeNull();
        archiveLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        archiveLabel.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_LabelWithMixedContent_LabelContainsCorrectCounts()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];

        archiveLabel.ChildDocumentFiles.Should().ContainSingle();
        archiveLabel.ChildDocumentDirectories.Should().ContainSingle();
        archiveLabel.LabelDirectories.Should().ContainSingle();
        archiveLabel.OrphanFiles.Should().ContainSingle();
        archiveLabel.AttachmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_LabelWithMixedContent_DocumentFileHasCorrectProperties()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];
        DoxFile documentFile = archiveLabel.ChildDocumentFiles[0];
        
        documentFile.Should().NotBeNull();
        documentFile.IsDoxDocument.Should().BeTrue();
        documentFile.IsDoxData.Should().BeFalse();
        documentFile.DocumentType.Should().Be("customer");
        documentFile.Parent.Should().BeSameAs(archiveLabel);
    }

    [Fact]
    public void Create_LabelWithMixedContent_DocumentDirectoryHasCorrectProperties()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];
        DoxDirectory documentDirectory = archiveLabel.ChildDocumentDirectories[0];
        
        documentDirectory.Should().NotBeNull();
        documentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        documentDirectory.DocumentType.Should().Be("customer");
        documentDirectory.Parent.Should().BeSameAs(archiveLabel);
    }

    [Fact]
    public void Create_LabelWithMixedContent_NestedLabelHasCorrectProperties()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];
        DoxDirectory legacyLabel = archiveLabel.LabelDirectories[0];
        
        legacyLabel.Should().NotBeNull();
        legacyLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        legacyLabel.Parent.Should().BeSameAs(archiveLabel);
    }

    [Fact]
    public void Create_LabelWithMixedContent_NestedLabelContainsOrphanFile()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];
        DoxDirectory legacyLabel = archiveLabel.LabelDirectories[0];
        
        legacyLabel.OrphanFiles.Should().ContainSingle();
        legacyLabel.ChildDocumentFiles.Should().BeEmpty();
        legacyLabel.AttachmentFiles.Should().BeEmpty();
        legacyLabel.ChildDocumentDirectories.Should().BeEmpty();
        legacyLabel.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_LabelWithMixedContent_OrphanFileHasCorrectProperties()
    {
        // Assert
        DoxDirectory archiveLabel = doxRootDirectory.LabelDirectories[0];
        DoxFile orphanFile = archiveLabel.OrphanFiles[0];
        
        orphanFile.Should().NotBeNull();
        orphanFile.IsDoxDocument.Should().BeFalse();
        orphanFile.IsDoxData.Should().BeFalse();
        orphanFile.Parent.Should().BeSameAs(archiveLabel);
    }
}
