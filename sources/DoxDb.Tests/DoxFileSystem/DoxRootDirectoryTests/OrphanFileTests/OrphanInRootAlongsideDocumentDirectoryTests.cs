using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class OrphanInRootAlongsideDocumentDirectoryTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public OrphanInRootAlongsideDocumentDirectoryTests()
    {
        temporaryDatabase = new TemporaryDatabase();
        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");
        temporaryDatabase.CreateTextFile("file.txt");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OrphanWithDocumentDirectory_RecognizesBoth()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();
        doxRootDirectory.OrphanFiles.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OrphanWithDocumentDirectory_OrphanFileHasCorrectProperties()
    {
        DoxFile orphanFile = doxRootDirectory.OrphanFiles[0];

        orphanFile.IsDoxDocument.Should().BeFalse();
        orphanFile.IsDataFile.Should().BeFalse();
        orphanFile.DocumentType.Should().BeNull();
        orphanFile.DocumentName.Should().BeNull();
        orphanFile.Parent.Should().BeNull();
    }
}
