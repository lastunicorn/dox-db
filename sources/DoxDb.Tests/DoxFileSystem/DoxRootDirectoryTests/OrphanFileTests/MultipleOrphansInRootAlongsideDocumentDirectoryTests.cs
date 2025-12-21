using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class MultipleOrphansInRootAlongsideDocumentDirectoryTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public MultipleOrphansInRootAlongsideDocumentDirectoryTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");
        temporaryDatabase.CreateTextFile("file.txt");
        temporaryDatabase.CreateTextFile("file.xml");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MultipleOrphansWithDocumentDirectory_RecognizesAll()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();
        doxRootDirectory.OrphanFiles.Should().HaveCount(2);

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleOrphansWithDocumentDirectory_AllOrphansAreNotDoxDocuments()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.IsDoxDocument.Should().BeFalse());
    }

    [Fact]
    public void Create_MultipleOrphansWithDocumentDirectory_AllOrphansAreNotDoxData()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.IsDataFile.Should().BeFalse());
    }

    [Fact]
    public void Create_MultipleOrphansWithDocumentDirectory_AllOrphansHaveNoParent()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.Parent.Should().BeNull());
    }

    [Fact]
    public void Create_MultipleOrphansWithDocumentDirectory_AllOrphansHaveNoDocumentType()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.DocumentType.Should().BeNull());
    }
}
