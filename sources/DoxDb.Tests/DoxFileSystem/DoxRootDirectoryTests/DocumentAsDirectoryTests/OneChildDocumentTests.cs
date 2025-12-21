using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsDirectoryTests;

public sealed class OneChildDocumentTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public OneChildDocumentTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");
        
        temporaryDatabase.CreateSubdirectory("john/123");
        temporaryDatabase.CreateTextFile("123.order.json", "john/123");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_ParentWithOneChildDocument_RecognizesCorrectCounts()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_ParentWithOneChildDocument_ParentIsRecognizedAsDocument()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        parentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        parentDirectory.DocumentType.Should().Be("customer");
    }

    [Fact]
    public void Create_ParentWithOneChildDocument_ChildIsRecognizedAsDocument()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        parentDirectory.ChildDocumentDirectories.Should().ContainSingle();
        
        DoxDirectory childDirectory = parentDirectory.ChildDocumentDirectories[0];
        childDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
    }

    [Fact]
    public void Create_ParentWithOneChildDocument_ChildHasCorrectDocumentType()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory childDirectory = parentDirectory.ChildDocumentDirectories[0];
        
        childDirectory.DocumentType.Should().Be("order");
    }

    [Fact]
    public void Create_ParentWithOneChildDocument_ChildHasParentSet()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory childDirectory = parentDirectory.ChildDocumentDirectories[0];
        
        childDirectory.Parent.Should().Be(parentDirectory);
    }
}
