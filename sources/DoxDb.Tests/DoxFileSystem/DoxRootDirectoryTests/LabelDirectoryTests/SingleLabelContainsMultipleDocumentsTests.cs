using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class SingleLabelContainsMultipleDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public SingleLabelContainsMultipleDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("label1");

        temporaryDatabase.CreateSubdirectory("label1/customer-jane");
        temporaryDatabase.CreateTextFile("dox-data.json", "label1/customer-jane");

        temporaryDatabase.CreateSubdirectory("label1/customer-bob");
        temporaryDatabase.CreateTextFile("dox-data.json", "label1/customer-bob");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_SingleLabelWithMultipleDocuments_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.LabelDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_SingleLabelWithMultipleDocuments_LabelContainsTwoDocuments()
    {
        // Assert
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];

        labelDirectory.ChildDocumentDirectories.Should().HaveCount(2);

        labelDirectory.ChildDocumentFiles.Should().BeEmpty();
        labelDirectory.AttachmentFiles.Should().BeEmpty();
        labelDirectory.OrphanFiles.Should().BeEmpty();
        labelDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_SingleLabelWithMultipleDocuments_FirstDocumentHasCorrectProperties()
    {
        // Assert
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        DoxDirectory firstDocument = labelDirectory.ChildDocumentDirectories[0];
        
        firstDocument.Should().NotBeNull();
        firstDocument.DirectoryType.Should().Be(DoxDirectoryType.Document);
        firstDocument.DocumentType.Should().Be("customer");
        firstDocument.Parent.Should().BeSameAs(labelDirectory);
    }

    [Fact]
    public void Create_SingleLabelWithMultipleDocuments_SecondDocumentHasCorrectProperties()
    {
        // Assert
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        DoxDirectory secondDocument = labelDirectory.ChildDocumentDirectories[1];
        
        secondDocument.Should().NotBeNull();
        secondDocument.DirectoryType.Should().Be(DoxDirectoryType.Document);
        secondDocument.DocumentType.Should().Be("customer");
        secondDocument.Parent.Should().BeSameAs(labelDirectory);
    }
}
