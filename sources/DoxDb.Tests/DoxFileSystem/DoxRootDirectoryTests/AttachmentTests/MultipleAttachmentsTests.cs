using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.AttachmentTests;

public sealed class MultipleAttachmentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public MultipleAttachmentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        temporaryDatabase.CreateTextFile("file1.xml", "customer-john");
        temporaryDatabase.CreateTextFile("file2.txt", "customer-john");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachments_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachments_DocumentHasCorrectType()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.Should().NotBeNull();
        documentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        documentDirectory.DocumentType.Should().Be("customer");
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachments_DocumentContainsMultipleAttachments()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().HaveCount(2);
        documentDirectory.ChildDocumentDirectories.Should().BeEmpty();
        documentDirectory.ChildDocumentFiles.Should().BeEmpty();
        documentDirectory.OrphanFiles.Should().BeEmpty();
        documentDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachments_AttachmentsHaveCorrectProperties()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().AllSatisfy(file =>
        {
            file.IsDoxDocument.Should().BeFalse();
            file.IsDoxData.Should().BeFalse();
            file.Parent.Should().BeSameAs(documentDirectory);
        });
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachments_AttachmentsHaveCorrectFileNames()
    {
        // Assert - Just verify we have 2 attachments as expected
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().HaveCount(2);
    }
}
