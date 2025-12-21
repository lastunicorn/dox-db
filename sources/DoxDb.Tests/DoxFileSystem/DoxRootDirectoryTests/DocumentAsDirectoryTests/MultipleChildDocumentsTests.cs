using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsDirectoryTests;

public sealed class MultipleChildDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public MultipleChildDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("john");
        temporaryDatabase.CreateTextFile("john.customer.json", "john");
        
        temporaryDatabase.CreateSubdirectory("john/123");
        temporaryDatabase.CreateTextFile("123.order.json", "john/123");
        
        temporaryDatabase.CreateSubdirectory("john/124");
        temporaryDatabase.CreateTextFile("124.order.json", "john/124");

        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_ParentWithMultipleChildDocuments_RecognizesCorrectCounts()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_ParentWithMultipleChildDocuments_ParentContainsTwoChildren()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        parentDirectory.ChildDocumentDirectories.Should().HaveCount(2);

        parentDirectory.ChildDocumentFiles.Should().BeEmpty();
        parentDirectory.AttachmentFiles.Should().BeEmpty();
        parentDirectory.OrphanFiles.Should().BeEmpty();
        parentDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_ParentWithMultipleChildDocuments_AllChildrenAreRecognizedAsDocuments()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        parentDirectory.ChildDocumentDirectories.Should().AllSatisfy(dir => 
            dir.DirectoryType.Should().Be(DoxDirectoryType.Document));
    }

    [Fact]
    public void Create_ParentWithMultipleChildDocuments_AllChildrenHaveCorrectDocumentType()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        parentDirectory.ChildDocumentDirectories.Should().AllSatisfy(dir => 
            dir.DocumentType.Should().Be("order"));
    }

    [Fact]
    public void Create_ParentWithMultipleChildDocuments_AllChildrenHaveParentSet()
    {
        DoxDirectory parentDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        parentDirectory.ChildDocumentDirectories.Should().AllSatisfy(dir => 
            dir.Parent.Should().Be(parentDirectory));
    }
}
