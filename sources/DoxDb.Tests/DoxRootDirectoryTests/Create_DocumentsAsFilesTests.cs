using DustInTheWind.DoxDb.New;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxRootDirectoryTests;

public sealed class Create_DocumentsAsFilesTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public Create_DocumentsAsFilesTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_OneDocumentFileInRoot_RecognizesDocument()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");

        // Act
        DoxRootDirectory doxRootDirectory = new(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.DocumentFiles.Should().ContainSingle();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.DocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();

        DoxFile doxFile = doxRootDirectory.DocumentFiles[0];

        doxFile.Should().NotBeNull();
        doxFile.IsDoxDocument.Should().BeTrue();
        doxFile.IsDoxData.Should().BeFalse();
        doxFile.DocumentType.Should().Be("customer");
        doxFile.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MultipleDocumentFilesInRoot_RecognizesAllDocuments()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateTextFile("dox-customer-jane-smith.json");
        temporaryDatabase.CreateTextFile("dox-order-12345.json");

        // Act
        DoxRootDirectory doxRootDirectory = new(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.DocumentFiles.Should().HaveCount(3);
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.DocumentDirectories.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();

        doxRootDirectory.DocumentFiles.Should().Contain(x=> x.DocumentType == "customer" && x.DocumentName == "john-doe");
        doxRootDirectory.DocumentFiles.Should().Contain(x => x.DocumentType == "customer" && x.DocumentName == "jane-smith");
        doxRootDirectory.DocumentFiles.Should().Contain(x => x.DocumentType == "order" && x.DocumentName == "12345");
    }

    [Fact]
    public void Create_MixedDocumentFilesAndDirectories_RecognizesBothSeparately()
    {
        // Arrange
        temporaryDatabase.CreateTextFile("dox-customer-john-doe.json");
        temporaryDatabase.CreateSubdirectory("customer-jane-smith");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane-smith");

        // Act
        DoxRootDirectory doxRootDirectory = new(temporaryDatabase.RootPath);

        // Assert
        doxRootDirectory.DocumentFiles.Should().HaveCount(1);
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.DocumentDirectories.Should().HaveCount(1);
        doxRootDirectory.LabelDirectories.Should().BeEmpty();

        DoxFile johnDoe = doxRootDirectory.DocumentFiles[0];
        johnDoe.Should().NotBeNull();
        johnDoe.IsDoxDocument.Should().BeTrue();
        johnDoe.IsDoxData.Should().BeFalse();
        johnDoe.DocumentType.Should().Be("customer");
        johnDoe.Parent.Should().BeNull();

        DoxDirectory janeSmith = doxRootDirectory.DocumentDirectories[0];
        janeSmith.Should().NotBeNull();
        janeSmith.DocumentFiles.Should().BeEmpty();
        janeSmith.AttachmentFiles.Should().BeEmpty();
        janeSmith.OrphanFiles.Should().BeEmpty();
        janeSmith.DocumentDirectories.Should().BeEmpty();
        janeSmith.LabelDirectories.Should().BeEmpty();

        janeSmith.DirectoryType.Should().Be(DoxDirectoryType.Document);
        janeSmith.DocumentType.Should().Be("customer");
        janeSmith.Parent.Should().BeNull();
    }
}
