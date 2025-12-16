using DustInTheWind.JFileDb.New;
using DustInTheWind.JFileDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.JFileDb.Tests.StorageCrawlerTests;

public class ParentRelationshipTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;

    public ParentRelationshipTests()
    {
        temporaryDatabase = new TemporaryDatabase();
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Open_RootLevelDocument_HasNoParent()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        result[0].Parent.Should().BeNull();
        result[0].TypeId.Should().Be("issuer");
    }

    [Fact]
    public void Open_ChildDocument_HasCorrectParent()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateMainDocument("emission", "romania");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        DocumentMetadata issuer = result[0];
        issuer.Parent.Should().BeNull();
        
        issuer.Children.Should().ContainSingle();
        DocumentMetadata emission = issuer.Children[0];
        emission.Parent.Should().BeSameAs(issuer);
        emission.TypeId.Should().Be("emission");
    }

    [Fact]
    public void Open_DeepHierarchy_MaintainsCorrectParentChain()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateMainDocument("emission", "romania");
        temporaryDatabase.CreateMainDocument("coin", "romania/al patrulea leu");
        temporaryDatabase.CreateMainDocument("banknote", "romania/al patrulea leu/series1");

        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        
        // Level 1: Issuer (root)
        DocumentMetadata issuer = result[0];
        issuer.Parent.Should().BeNull();
        issuer.TypeId.Should().Be("issuer");
        issuer.Children.Should().ContainSingle();

        // Level 2: Emission
        DocumentMetadata emission = issuer.Children[0];
        emission.Parent.Should().BeSameAs(issuer);
        emission.TypeId.Should().Be("emission");
        emission.Children.Should().ContainSingle();

        // Level 3: Coin 
        DocumentMetadata coin = emission.Children[0];
        coin.Parent.Should().BeSameAs(emission);
        coin.TypeId.Should().Be("coin");
        coin.Children.Should().ContainSingle();

        // Level 4: Banknote under coin
        DocumentMetadata banknote = coin.Children[0];
        banknote.Parent.Should().BeSameAs(coin);
        banknote.TypeId.Should().Be("banknote");
        banknote.Children.Should().BeEmpty();
    }

    [Fact]
    public void Open_SiblingDirectoriesWithDocuments_MaintainsCorrectParentChain()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateMainDocument("emission", "romania");
        temporaryDatabase.CreateMainDocument("coin", "romania/series1");
        temporaryDatabase.CreateMainDocument("banknote", "romania/series2");

        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        
        // Level 1: Issuer (root)
        DocumentMetadata issuer = result[0];
        issuer.Parent.Should().BeNull();
        issuer.TypeId.Should().Be("issuer");
        issuer.Children.Should().ContainSingle();

        // Level 2: Emission
        DocumentMetadata emission = issuer.Children[0];
        emission.Parent.Should().BeSameAs(issuer);
        emission.TypeId.Should().Be("emission");
        emission.Children.Should().HaveCount(2);

        // Level 3: Coin and Banknote (sibling directories)
        DocumentMetadata coin = emission.Children.First(x => x.TypeId == "coin");
        DocumentMetadata banknote = emission.Children.First(x => x.TypeId == "banknote");
        
        coin.Parent.Should().BeSameAs(emission);
        banknote.Parent.Should().BeSameAs(emission);
        coin.Children.Should().BeEmpty();
        banknote.Children.Should().BeEmpty();
    }

    [Fact]
    public void Open_LocalChildDocument_HasCorrectParent()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateChildDocument("emission");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        DocumentMetadata issuer = result[0];
        issuer.Parent.Should().BeNull();
        issuer.Children.Should().ContainSingle();

        DocumentMetadata emission = issuer.Children[0];
        emission.Parent.Should().BeSameAs(issuer);
        emission.TypeId.Should().Be("emission");
    }

    [Fact]
    public void Open_MultipleChildrenAtSameLevel_AllHaveSameParent()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateMainDocument("emission", "romania");
        temporaryDatabase.CreateChildDocument("coin", "romania");
        temporaryDatabase.CreateChildDocument("banknote", "romania");

        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        DocumentMetadata issuer = result[0];
        issuer.Children.Should().ContainSingle();

        DocumentMetadata emission = issuer.Children[0];
        emission.Children.Should().HaveCount(2);

        foreach (DocumentMetadata child in emission.Children)
        {
            child.Parent.Should().BeSameAs(emission);
        }
    }

    [Fact]
    public void Open_OrphanedChildDocuments_AttachedToCorrectParent()
    {
        // Arrange
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateMainDocument("emission", "romania");
        temporaryDatabase.CreateChildDocument("coin", "romania/al patrulea leu");

        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        DocumentMetadata issuer = result[0];
        DocumentMetadata emission = issuer.Children[0];
        
        emission.Children.Should().ContainSingle();
        DocumentMetadata coin = emission.Children[0];
        coin.Parent.Should().BeSameAs(emission);
        coin.TypeId.Should().Be("coin");
    }

    [Fact]
    public void Open_StandaloneChildDocument_HasNoParent()
    {
        // Arrange
        temporaryDatabase.CreateChildDocument("emission");
        StorageCrawler crawler = new(temporaryDatabase.RootPath);

        // Act
        crawler.Open();
        List<DocumentMetadata> result = crawler.Items;

        // Assert
        result.Should().ContainSingle();
        DocumentMetadata emission = result[0];
        emission.Parent.Should().BeNull();
        emission.TypeId.Should().Be("emission");
    }
}