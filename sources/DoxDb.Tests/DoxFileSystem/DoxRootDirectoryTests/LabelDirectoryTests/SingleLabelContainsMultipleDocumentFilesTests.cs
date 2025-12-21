using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class SingleLabelContainsMultipleDocumentFilesTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxDirectory doxRootDirectory;

    public SingleLabelContainsMultipleDocumentFilesTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customers");

        temporaryDatabase.CreateTextFile("dox-john.customer.json", "customers");
        temporaryDatabase.CreateTextFile("dox-jane.customer.json", "customers");

        // Act
        doxRootDirectory = DoxDirectory.LoadAsRoot(temporaryDatabase.RootPath);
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
        firstFile.IsDataFile.Should().BeFalse();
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
        secondFile.IsDataFile.Should().BeFalse();
        secondFile.DocumentType.Should().Be("customer");
        secondFile.Parent.Should().BeSameAs(labelDirectory);
    }
}
