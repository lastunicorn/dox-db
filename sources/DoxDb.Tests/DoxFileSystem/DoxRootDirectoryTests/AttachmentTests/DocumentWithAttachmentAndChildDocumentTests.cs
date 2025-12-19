using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.AttachmentTests;

public sealed class DocumentWithAttachmentAndChildDocumentTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public DocumentWithAttachmentAndChildDocumentTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        temporaryDatabase.CreateTextFile("photo.jpg", "customer-john");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DocumentWithAttachmentAndChildDocument_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithAttachmentAndChildDocument_ParentDocumentHasCorrectType()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.Should().NotBeNull();
        customerDocument.DirectoryType.Should().Be(DoxDirectoryType.Document);
        customerDocument.DocumentType.Should().Be("customer");
        customerDocument.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_DocumentWithAttachmentAndChildDocument_ParentDocumentContainsBothTypes()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.AttachmentFiles.Should().ContainSingle();
        customerDocument.ChildDocumentDirectories.Should().ContainSingle();
        customerDocument.ChildDocumentFiles.Should().BeEmpty();
        customerDocument.OrphanFiles.Should().BeEmpty();
        customerDocument.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithAttachmentAndChildDocument_AttachmentHasCorrectProperties()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        DoxFile attachmentFile = customerDocument.AttachmentFiles[0];

        attachmentFile.Should().NotBeNull();
        attachmentFile.IsDoxDocument.Should().BeFalse();
        attachmentFile.IsDoxData.Should().BeFalse();
        attachmentFile.Parent.Should().BeSameAs(customerDocument);
    }

    [Fact]
    public void Create_DocumentWithAttachmentAndChildDocument_ChildDocumentHasCorrectProperties()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory childDocument = customerDocument.ChildDocumentDirectories[0];

        childDocument.Should().NotBeNull();
        childDocument.DirectoryType.Should().Be(DoxDirectoryType.Document);
        childDocument.DocumentType.Should().Be("order");
        childDocument.Parent.Should().BeSameAs(customerDocument);
    }

    [Fact]
    public void Create_DocumentWithAttachmentAndChildDocument_ChildDocumentIsEmpty()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory childDocument = customerDocument.ChildDocumentDirectories[0];

        childDocument.AttachmentFiles.Should().BeEmpty();
        childDocument.ChildDocumentDirectories.Should().BeEmpty();
        childDocument.ChildDocumentFiles.Should().BeEmpty();
        childDocument.OrphanFiles.Should().BeEmpty();
        childDocument.LabelDirectories.Should().BeEmpty();
    }
}
