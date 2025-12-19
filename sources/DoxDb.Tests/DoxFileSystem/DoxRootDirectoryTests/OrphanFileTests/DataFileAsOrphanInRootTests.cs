using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class DataFileAsOrphanInRootTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public DataFileAsOrphanInRootTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateTextFile("dox-data.json");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DataFileInRoot_RecognizesAsOrphan()
    {
        doxRootDirectory.OrphanFiles.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DataFileInRoot_OrphanFileIsDoxData()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.IsDoxData.Should().BeTrue();
    }

    [Fact]
    public void Create_DataFileInRoot_OrphanFileIsNotDoxDocument()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.IsDoxDocument.Should().BeFalse();
    }

    [Fact]
    public void Create_DataFileInRoot_OrphanFileHasNoParent()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_DataFileInRoot_OrphanFileHasNoDocumentType()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.DocumentType.Should().BeNull();
    }

    [Fact]
    public void Create_DataFileInRoot_OrphanFileHasNoDocumentName()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.DocumentName.Should().BeNull();
    }
}
