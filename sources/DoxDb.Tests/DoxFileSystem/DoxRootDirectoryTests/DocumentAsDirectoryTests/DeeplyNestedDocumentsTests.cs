using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsDirectoryTests;

public sealed class DeeplyNestedDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public DeeplyNestedDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123/shipment-456");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123/shipment-456");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123/shipment-456/package-789");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123/shipment-456/package-789");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_RecognizesCorrectCountsAtRoot()
    {
        doxRootDirectory.DocumentDirectories.Should().ContainSingle();

        doxRootDirectory.DocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_FirstLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.DocumentDirectories[0];
        
        customerDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        customerDirectory.DocumentType.Should().Be("customer");
        customerDirectory.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_SecondLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.DocumentDirectories[0];
        
        customerDirectory.DocumentDirectories.Should().ContainSingle();
        
        DoxDirectory orderDirectory = customerDirectory.DocumentDirectories[0];
        orderDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        orderDirectory.DocumentType.Should().Be("order");
        orderDirectory.Parent.Should().Be(customerDirectory);
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_ThirdLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.DocumentDirectories[0];
        DoxDirectory orderDirectory = customerDirectory.DocumentDirectories[0];
        
        orderDirectory.DocumentDirectories.Should().ContainSingle();
        
        DoxDirectory shipmentDirectory = orderDirectory.DocumentDirectories[0];
        shipmentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        shipmentDirectory.DocumentType.Should().Be("shipment");
        shipmentDirectory.Parent.Should().Be(orderDirectory);
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_FourthLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.DocumentDirectories[0];
        DoxDirectory orderDirectory = customerDirectory.DocumentDirectories[0];
        DoxDirectory shipmentDirectory = orderDirectory.DocumentDirectories[0];
        
        shipmentDirectory.DocumentDirectories.Should().ContainSingle();
        
        DoxDirectory packageDirectory = shipmentDirectory.DocumentDirectories[0];
        packageDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        packageDirectory.DocumentType.Should().Be("package");
        packageDirectory.Parent.Should().Be(shipmentDirectory);
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_DeepestLevelHasNoChildren()
    {
        DoxDirectory customerDirectory = doxRootDirectory.DocumentDirectories[0];
        DoxDirectory orderDirectory = customerDirectory.DocumentDirectories[0];
        DoxDirectory shipmentDirectory = orderDirectory.DocumentDirectories[0];
        DoxDirectory packageDirectory = shipmentDirectory.DocumentDirectories[0];
        
        packageDirectory.DocumentDirectories.Should().BeEmpty();
        packageDirectory.DocumentFiles.Should().BeEmpty();
        packageDirectory.AttachmentFiles.Should().BeEmpty();
        packageDirectory.OrphanFiles.Should().BeEmpty();
        packageDirectory.LabelDirectories.Should().BeEmpty();
    }
}
