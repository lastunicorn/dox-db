using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests;

public sealed class NoDatabaseTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public NoDatabaseTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_NoRootDirectory_AllCollectionsAreEmpty()
    {
        // Arrange
        string directoryName = Guid.NewGuid().ToString();
        string nonExistentPath = Path.Combine(Path.GetTempPath(), directoryName);

        // Act
        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(nonExistentPath);

        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_EmptyDatabase_AllCollectionsAreEmpty()
    {
        // Act
        DoxDirectory doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }
}
