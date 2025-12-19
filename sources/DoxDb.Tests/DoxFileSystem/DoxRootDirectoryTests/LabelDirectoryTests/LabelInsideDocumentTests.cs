using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class LabelInsideDocumentTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public LabelInsideDocumentTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customer-jane");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane");

        temporaryDatabase.CreateSubdirectory("customer-jane/orders");

        temporaryDatabase.CreateSubdirectory("customer-jane/orders/order-12");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane/orders/order-12");

        temporaryDatabase.CreateSubdirectory("customer-jane/orders/order-11");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-jane/orders/order-11");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_LabelInsideDocument_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.LabelDirectories.Should().BeEmpty();
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_LabelInsideDocument_DocumentHasCorrectProperties()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.Should().NotBeNull();
        customerDocument.DirectoryType.Should().Be(DoxDirectoryType.Document);
        customerDocument.DocumentType.Should().Be("customer");
        customerDocument.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_LabelInsideDocument_DocumentContainsLabelAndAttachment()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];

        customerDocument.LabelDirectories.Should().ContainSingle();

        customerDocument.AttachmentFiles.Should().BeEmpty();
        customerDocument.ChildDocumentDirectories.Should().BeEmpty();
        customerDocument.ChildDocumentFiles.Should().BeEmpty();
        customerDocument.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_LabelInsideDocument_LabelHasCorrectProperties()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory ordersLabel = customerDocument.LabelDirectories[0];
        
        ordersLabel.Should().NotBeNull();
        ordersLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        ordersLabel.Parent.Should().BeSameAs(customerDocument);
    }

    [Fact]
    public void Create_LabelInsideDocument_LabelContainsTwoDocuments()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory ordersLabel = customerDocument.LabelDirectories[0];
        
        ordersLabel.ChildDocumentDirectories.Should().HaveCount(2);

        ordersLabel.ChildDocumentFiles.Should().BeEmpty();
        ordersLabel.AttachmentFiles.Should().BeEmpty();
        ordersLabel.OrphanFiles.Should().BeEmpty();
        ordersLabel.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_LabelInsideDocument_ChildDocumentsHaveCorrectProperties()
    {
        // Assert
        DoxDirectory customerDocument = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory ordersLabel = customerDocument.LabelDirectories[0];
        
        DoxDirectory firstOrder = ordersLabel.ChildDocumentDirectories[0];
        firstOrder.Should().NotBeNull();
        firstOrder.DirectoryType.Should().Be(DoxDirectoryType.Document);
        firstOrder.DocumentType.Should().Be("order");
        firstOrder.Parent.Should().BeSameAs(ordersLabel);

        DoxDirectory secondOrder = ordersLabel.ChildDocumentDirectories[1];
        secondOrder.Should().NotBeNull();
        secondOrder.DirectoryType.Should().Be(DoxDirectoryType.Document);
        secondOrder.DocumentType.Should().Be("order");
        secondOrder.Parent.Should().BeSameAs(ordersLabel);
    }
}
