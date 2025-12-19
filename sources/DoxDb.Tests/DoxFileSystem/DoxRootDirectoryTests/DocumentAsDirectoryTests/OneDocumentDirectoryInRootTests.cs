using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsDirectoryTests;

public sealed class OneDocumentDirectoryInRootTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public OneDocumentDirectoryInRootTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OneDocumentDirectory_RecognizesCorrectCounts()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_OneDocumentDirectory_DirectoryIsRecognizedAsDocument()
    {
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        documentDirectory.Should().NotBeNull();
        documentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
    }

    [Fact]
    public void Create_OneDocumentDirectory_DocumentTypeIsParsedCorrectly()
    {
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        documentDirectory.DocumentType.Should().Be("customer");
    }

    [Fact]
    public void Create_OneDocumentDirectory_ParentIsNull()
    {
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        documentDirectory.Parent.Should().BeNull();
    }
}
