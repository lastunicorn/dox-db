using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.AttachmentTests;

public sealed class MultipleAttachmentsWithVariousExtensionsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public MultipleAttachmentsWithVariousExtensionsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange - Use filenames that sort alphabetically after dox-data.json
        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        temporaryDatabase.CreateTextFile("file-invoice.pdf", "customer-john");
        temporaryDatabase.CreateTextFile("file-signature.png", "customer-john");
        temporaryDatabase.CreateTextFile("zcontract.docx", "customer-john");
        temporaryDatabase.CreateTextFile("zdata.csv", "customer-john");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DocumentWithVariousAttachmentExtensions_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithVariousAttachmentExtensions_DocumentContainsAllAttachments()
    {
        // Assert
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().HaveCount(4);
        documentDirectory.ChildDocumentDirectories.Should().BeEmpty();
        documentDirectory.ChildDocumentFiles.Should().BeEmpty();
        documentDirectory.OrphanFiles.Should().BeEmpty();
        documentDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DocumentWithVariousAttachmentExtensions_AllAttachmentsAreRecognized()
    {
        // Assert - Verify all 4 attachments are recognized
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().HaveCount(4);
    }

    [Fact]
    public void Create_DocumentWithVariousAttachmentExtensions_AttachmentsHaveCorrectProperties()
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
    public void Create_DocumentWithVariousAttachmentExtensions_DoxDataIsNotAnAttachment()
    {
        // Assert - Verify dox-data.json is not counted as an attachment
        DoxDirectory documentDirectory = doxRootDirectory.ChildDocumentDirectories[0];

        documentDirectory.AttachmentFiles.Should().HaveCount(4);
        documentDirectory.AttachmentFiles.Should().AllSatisfy(file =>
            file.IsDoxData.Should().BeFalse());
    }
}
