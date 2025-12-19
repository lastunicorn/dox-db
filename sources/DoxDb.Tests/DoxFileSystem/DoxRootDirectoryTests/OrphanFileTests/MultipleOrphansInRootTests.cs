using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.OrphanFileTests;

public sealed class MultipleOrphansInRootTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public MultipleOrphansInRootTests()
    {
        temporaryDatabase = new TemporaryDatabase();
        temporaryDatabase.CreateTextFile("file.txt");
        temporaryDatabase.CreateTextFile("file.xml");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MultipleOrphansInRoot_RecognizesAllOrphans()
    {
        doxRootDirectory.OrphanFiles.Should().HaveCount(2);

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleOrphansInRoot_AllOrphansAreNotDoxDocuments()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.IsDoxDocument.Should().BeFalse());
    }

    [Fact]
    public void Create_MultipleOrphansInRoot_AllOrphansAreNotDoxData()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.IsDoxData.Should().BeFalse());
    }

    [Fact]
    public void Create_MultipleOrphansInRoot_AllOrphansHaveNoParent()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.Parent.Should().BeNull());
    }

    [Fact]
    public void Create_MultipleOrphansInRoot_AllOrphansHaveNoDocumentType()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.DocumentType.Should().BeNull());
    }

    [Fact]
    public void Create_MultipleOrphansInRoot_AllOrphansHaveNoDocumentName()
    {
        doxRootDirectory.OrphanFiles.Should().AllSatisfy(file => file.DocumentName.Should().BeNull());
    }
}
