using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsDirectoryTests;

public sealed class MultipleDocumentDirectoriesInRootTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public MultipleDocumentDirectoriesInRootTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");
        
        temporaryDatabase.CreateSubdirectory("jane");
        temporaryDatabase.CreateTextFile("jane.customer.json", "jane");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MultipleDocumentDirectories_RecognizesCorrectCounts()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().HaveCount(2);

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleDocumentDirectories_AllAreRecognizedAsDocuments()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().AllSatisfy(dir => 
            dir.DirectoryType.Should().Be(DoxDirectoryType.Document));
    }

    [Fact]
    public void Create_MultipleDocumentDirectories_AllHaveCorrectDocumentType()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().AllSatisfy(dir => 
            dir.DocumentType.Should().Be("customer"));
    }

    [Fact]
    public void Create_MultipleDocumentDirectories_AllHaveNullParent()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().AllSatisfy(dir => 
            dir.Parent.Should().BeNull());
    }
}
