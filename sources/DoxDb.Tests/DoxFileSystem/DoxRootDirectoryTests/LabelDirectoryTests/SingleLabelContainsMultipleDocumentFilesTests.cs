using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class SingleLabelContainsMultipleDocumentFilesTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public SingleLabelContainsMultipleDocumentFilesTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customers");

        temporaryDatabase.CreateTextFile("dox-customer-john.json", "customers");
        temporaryDatabase.CreateTextFile("dox-customer-jane.json", "customers");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_SingleLabelWithDocumentFiles_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.LabelDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_SingleLabelWithDocumentFiles_LabelContainsTwoDocumentFiles()
    {
        // Assert
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];

        labelDirectory.ChildDocumentFiles.Should().HaveCount(2);

        labelDirectory.ChildDocumentDirectories.Should().BeEmpty();
        labelDirectory.AttachmentFiles.Should().BeEmpty();
        labelDirectory.OrphanFiles.Should().BeEmpty();
        labelDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_SingleLabelWithDocumentFiles_FirstDocumentFileHasCorrectProperties()
    {
        // Assert
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        DoxFile firstFile = labelDirectory.ChildDocumentFiles[0];

        firstFile.Should().NotBeNull();
        firstFile.IsDoxDocument.Should().BeTrue();
        firstFile.IsDoxData.Should().BeFalse();
        firstFile.DocumentType.Should().Be("customer");
        firstFile.Parent.Should().BeSameAs(labelDirectory);
    }

    [Fact]
    public void Create_SingleLabelWithDocumentFiles_SecondDocumentFileHasCorrectProperties()
    {
        // Assert
        DoxDirectory labelDirectory = doxRootDirectory.LabelDirectories[0];
        DoxFile secondFile = labelDirectory.ChildDocumentFiles[1];

        secondFile.Should().NotBeNull();
        secondFile.IsDoxDocument.Should().BeTrue();
        secondFile.IsDoxData.Should().BeFalse();
        secondFile.DocumentType.Should().Be("customer");
        secondFile.Parent.Should().BeSameAs(labelDirectory);
    }
}
