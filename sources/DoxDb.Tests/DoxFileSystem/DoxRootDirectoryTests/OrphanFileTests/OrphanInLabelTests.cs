using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class OrphanInLabelTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public OrphanInLabelTests()
    {
        temporaryDatabase = new TemporaryDatabase();
        temporaryDatabase.CreateSubdirectory("label1");
        temporaryDatabase.CreateTextFile("file.txt", "label1");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OrphanInLabel_LabelContainsOrphanFile()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];

        labelDirectory.OrphanFiles.Should().ContainSingle();

        labelDirectory.ChildDocumentFiles.Should().BeEmpty();
        labelDirectory.AttachmentFiles.Should().BeEmpty();
        labelDirectory.ChildDocumentDirectories.Should().BeEmpty();
        labelDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OrphanInLabel_OrphanFileHasCorrectProperties()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        DoxFile orphanFile = labelDirectory.OrphanFiles[0];

        orphanFile.IsDoxDocument.Should().BeFalse();
        orphanFile.IsDataFile.Should().BeFalse();
        orphanFile.DocumentType.Should().BeNull();
        orphanFile.DocumentName.Should().BeNull();
    }
}
