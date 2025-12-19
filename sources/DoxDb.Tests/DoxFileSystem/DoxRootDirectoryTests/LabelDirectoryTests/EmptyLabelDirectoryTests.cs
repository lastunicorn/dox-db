using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class EmptyLabelDirectoryTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public EmptyLabelDirectoryTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("empty-label");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_EmptyLabelDirectory_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.LabelDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_EmptyLabelDirectory_LabelHasCorrectType()
    {
        // Assert
        DoxDirectory emptyLabel = doxRootDirectory.LabelDirectories[0];
        emptyLabel.Should().NotBeNull();
        emptyLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        emptyLabel.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_EmptyLabelDirectory_LabelIsEmpty()
    {
        // Assert
        DoxDirectory emptyLabel = doxRootDirectory.LabelDirectories[0];

        emptyLabel.ChildDocumentDirectories.Should().BeEmpty();
        emptyLabel.ChildDocumentFiles.Should().BeEmpty();
        emptyLabel.AttachmentFiles.Should().BeEmpty();
        emptyLabel.OrphanFiles.Should().BeEmpty();
        emptyLabel.LabelDirectories.Should().BeEmpty();
    }
}
