using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class OrphanAlongsideDocumentFileTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public OrphanAlongsideDocumentFileTests()
    {
        temporaryDatabase = new TemporaryDatabase();
        temporaryDatabase.CreateTextFile("dox-customer-john.json");
        temporaryDatabase.CreateTextFile("file.txt");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OrphanWithDocumentFile_RecognizesBothFiles()
    {
        doxRootDirectory.ChildDocumentFiles.Should().ContainSingle();
        doxRootDirectory.OrphanFiles.Should().ContainSingle();

        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OrphanWithDocumentFile_OrphanFileHasCorrectProperties()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];

        orphanFile.IsDoxDocument.Should().BeFalse();
        orphanFile.IsDoxData.Should().BeFalse();
        orphanFile.DocumentType.Should().BeNull();
        orphanFile.DocumentName.Should().BeNull();
        orphanFile.Parent.Should().BeNull();
    }
}
