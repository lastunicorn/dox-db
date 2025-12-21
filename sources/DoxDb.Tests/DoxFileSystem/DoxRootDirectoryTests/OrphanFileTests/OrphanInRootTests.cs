using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class OrphanInRootTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public OrphanInRootTests()
    {
        temporaryDatabase = new TemporaryDatabase();
        temporaryDatabase.CreateTextFile("file.txt");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OneOrphanInRoot_RecognizesOrphanFile()
    {
        doxRootDirectory.OrphanFiles.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OneOrphanInRoot_OrphanFileIsNotDoxDocument()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.IsDoxDocument.Should().BeFalse();
    }

    [Fact]
    public void Create_OneOrphanInRoot_OrphanFileIsNotDoxData()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.IsDataFile.Should().BeFalse();
    }

    [Fact]
    public void Create_OneOrphanInRoot_OrphanFileHasNoParent()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_OneOrphanInRoot_OrphanFileHasNoDocumentType()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.DocumentType.Should().BeNull();
    }

    [Fact]
    public void Create_OneOrphanInRoot_OrphanFileHasNoDocumentName()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];
        orphanFile.DocumentName.Should().BeNull();
    }
}
