using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class OrphanInNestedLabelsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public OrphanInNestedLabelsTests()
    {
        temporaryDatabase = new TemporaryDatabase();
        temporaryDatabase.CreateSubdirectory("label1");
        temporaryDatabase.CreateSubdirectory("label1/label2");
        temporaryDatabase.CreateTextFile("file.txt", "label1/label2");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OrphanInNestedLabels_Label2ContainsOrphanFile()
    {
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];
        DoxDirectory label2 = label1.LabelDirectories[0];

        label2.OrphanFiles.Should().ContainSingle();

        label2.ChildDocumentFiles.Should().BeEmpty();
        label2.AttachmentFiles.Should().BeEmpty();
        label2.ChildDocumentDirectories.Should().BeEmpty();
        label2.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OrphanInNestedLabels_OrphanFileHasCorrectProperties()
    {
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];
        DoxDirectory label2 = label1.LabelDirectories[0];
        DoxFile orphanFile = label2.OrphanFiles[0];

        orphanFile.IsDoxDocument.Should().BeFalse();
        orphanFile.IsDoxData.Should().BeFalse();
        orphanFile.DocumentType.Should().BeNull();
        orphanFile.DocumentName.Should().BeNull();
    }
}
