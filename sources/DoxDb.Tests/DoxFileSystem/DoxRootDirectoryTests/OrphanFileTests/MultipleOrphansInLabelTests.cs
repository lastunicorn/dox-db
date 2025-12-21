using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class MultipleOrphansInLabelTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public MultipleOrphansInLabelTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("label1");
        temporaryDatabase.CreateTextFile("file.txt", "label1");
        temporaryDatabase.CreateTextFile("file.xml", "label1");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MultipleOrphansInLabel_LabelContains2Orphans()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        
        labelDirectory.OrphanFiles.Should().HaveCount(2);

        labelDirectory.ChildDocumentFiles.Should().BeEmpty();
        labelDirectory.AttachmentFiles.Should().BeEmpty();
        labelDirectory.ChildDocumentDirectories.Should().BeEmpty();
        labelDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleOrphansInLabel_AllOrphansAreNotDoxDocuments()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        labelDirectory.OrphanFiles.Should().AllSatisfy(file => file.IsDoxDocument.Should().BeFalse());
    }

    [Fact]
    public void Create_MultipleOrphansInLabel_AllOrphansAreNotDoxData()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        labelDirectory.OrphanFiles.Should().AllSatisfy(file => file.IsDataFile.Should().BeFalse());
    }

    [Fact]
    public void Create_MultipleOrphansInLabel_AllOrphansHaveNoDocumentType()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        labelDirectory.OrphanFiles.Should().AllSatisfy(file => file.DocumentType.Should().BeNull());
    }

    [Fact]
    public void Create_MultipleOrphansInLabel_AllOrphansHaveCorrectParent()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        labelDirectory.OrphanFiles.Should().AllSatisfy(file => file.Parent.Should().Be(labelDirectory));
    }

    [Fact]
    public void Create_MultipleOrphansInLabel_AllOrphansHaveNoDocumentName()
    {
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        labelDirectory.OrphanFiles.Should().AllSatisfy(file => file.DocumentName.Should().BeNull());
    }
}
