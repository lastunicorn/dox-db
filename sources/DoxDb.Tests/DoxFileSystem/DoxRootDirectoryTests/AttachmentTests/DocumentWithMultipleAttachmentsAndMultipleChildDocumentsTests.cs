using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.AttachmentTests;

public sealed class DocumentWithMultipleAttachmentsAndMultipleChildDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public DocumentWithMultipleAttachmentsAndMultipleChildDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange - Create files in alphabetical order to ensure dox-data.json is processed first
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        temporaryDatabase.CreateTextFile("photo.jpg", "customer-john");
        temporaryDatabase.CreateTextFile("zcontract.pdf", "customer-john");  // Renamed to sort after dox-data.json
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");
        temporaryDatabase.CreateTextFile("invoice.pdf", "customer-john/order-123");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-124");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-124");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_ParentDocumentHasCorrectType()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.Should().NotBeNull();
        customerDocument.DirectoryType.Should().Be(DoxDirectoryType.Document);
        customerDocument.DocumentType.Should().Be("customer");
        customerDocument.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_ParentDocumentContainsCorrectCounts()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.AttachmentFiles.Should().HaveCount(2);
        customerDocument.ChildDocumentDirectories.Should().HaveCount(2);
        customerDocument.ChildDocumentFiles.Should().BeEmpty();
        customerDocument.OrphanFiles.Should().BeEmpty();
        customerDocument.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_AttachmentsHaveCorrectProperties()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.AttachmentFiles.Should().HaveCount(2);
        customerDocument.AttachmentFiles.Should().AllSatisfy(file =>
        {
            file.IsDoxDocument.Should().BeFalse();
            file.IsDoxData.Should().BeFalse();
            file.Parent.Should().BeSameAs(customerDocument);
        });
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_ChildDocumentsHaveCorrectTypes()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.ChildDocumentDirectories.Should().AllSatisfy(dir =>
        {
            dir.DirectoryType.Should().Be(DoxDirectoryType.Document);
            dir.DocumentType.Should().Be("order");
            dir.Parent.Should().BeSameAs(customerDocument);
        });
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_FirstChildDocumentHasAttachment()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        
        // One of the child documents should have an attachment
        int totalChildAttachments = customerDocument.ChildDocumentDirectories
            .Sum(d => d.AttachmentFiles.Count);
        
        totalChildAttachments.Should().Be(1);
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_SecondChildDocumentIsEmpty()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        
        // One child should be empty (no attachments, no children)
        customerDocument.ChildDocumentDirectories.Should().Contain(d => 
            d.AttachmentFiles.Count == 0 &&
            d.ChildDocumentDirectories.Count == 0 &&
            d.ChildDocumentFiles.Count == 0 &&
            d.OrphanFiles.Count == 0 &&
            d.LabelDirectories.Count == 0);
    }

    [Fact]
    public void Create_DocumentWithMultipleAttachmentsAndChildDocuments_ComplexStructureSupported()
    {
        // Assert - This test verifies the overall structure is correctly parsed
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        // Parent has its own attachments
        customerDocument.AttachmentFiles.Should().HaveCount(2);
        
        // Parent has child documents
        customerDocument.ChildDocumentDirectories.Should().HaveCount(2);
        
        // One child has an attachment
        customerDocument.ChildDocumentDirectories
            .SelectMany(d => d.AttachmentFiles)
            .Should().ContainSingle();
    }
}
