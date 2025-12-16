# JFileDb Database Structure

## Overview

JFileDb is a file-based database system that stores entities as JSON files in a hierarchical directory structure. It provides automatic change tracking and persistence through an Entity Framework-like API.

## Core Concepts

### 1. Entities

All entities must implement the `IEntity` interface:

```csharp
public interface IEntity
{
    string Id { get; }
}
```

The `Id` property uniquely identifies each entity instance.

### 2. Entity States

Entities can be in one of four states during their lifecycle:

- **Unchanged**: Entity has not been modified since it was loaded or last saved
- **Added**: Entity is new and will be inserted when changes are saved
- **Modified**: Entity has been modified and will be updated when changes are saved
- **Deleted**: Entity has been marked for deletion and will be deleted when changes are saved

### 3. Document Types

The database supports two types of document files:

#### Main Documents (m- prefix)
- Filename pattern: `m-{typeId}.json`
- Represents primary entities that can have child documents
- Must be placed in their own directory or subdirectory
- Example: `m-issuer.json`, `m-emission.json`

#### Child Documents (c- prefix)
- Filename pattern: `c-{typeId}.json`
- Represents entities that are children of a parent document
- Can be placed in the same directory as their parent document
- Example: `c-banknote.json`, `c-coin.json`

**Important**: Only `.json` files with valid prefixes are recognized by the database.

## Directory Structure Rules

### Basic Structure

The database uses a hierarchical directory structure where:

1. **Root Directory**: The top-level directory (specified by connection string)
2. **Entity Directories**: Subdirectories that organize related entities
3. **Document Files**: JSON files that store entity data

### Valid Structure Patterns

#### Pattern 1: Simple Flat Structure
```
root/
??? m-issuer.json
??? m-emission.json
```

#### Pattern 2: Hierarchical Structure
```
root/
??? m-issuer.json
??? romania/
    ??? m-emission.json
    ??? primul-leu/
        ??? m-coin.json
        ??? m-banknote.json
```

#### Pattern 3: Parent with Co-located Children
```
root/
??? m-issuer.json
??? c-emission.json          # Child in same directory as parent
??? c-banknote.json          # Another child in same directory
```

#### Pattern 4: Mixed Structure
```
root/
??? m-issuer.json
??? c-emission.json          # Child in same directory
??? romania/
    ??? m-emission.json      # Main document in subdirectory
    ??? primul-leu/
    ?   ??? c-banknote.json  # Child in subdirectory
    ?   ??? series1/
    ?       ??? m-coin.json
    ??? al-doilea-leu/
        ??? m-coin.json
```

### Directory Naming

- Directory names can contain any valid filesystem characters
- Use descriptive names that reflect the entity hierarchy
- Paths are case-sensitive on Linux/Unix systems
- Use forward slashes (`/`) or backslashes (`\`) as path separators (framework handles both)

## File Content Structure

### JSON Format

All document files contain JSON-serialized entity data:

```json
{
  "Name": "Romania",
  "Comments": "Optional comments"
}
```

The JSON structure depends on the entity type and its properties. The database uses Newtonsoft.Json for serialization with `Formatting.Indented` for readability.

### Empty Files

Files can contain minimal JSON (`{}`) for testing or placeholder purposes, but production files should contain actual entity data.

## Database Context Implementation

### Creating a DbContext

To use JFileDb, create a custom DbContext:

```csharp
public class BaniDbContext : DbContext
{
    private readonly string connectionString;

    public ObservableEntityCollection<Issuer> Issuers { get; }

    public BaniDbContext(string connectionString)
    {
        this.connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        Issuers = new ObservableEntityCollection<Issuer>();
        
        LoadIssuers(); // Load entities from file system
    }

    protected override void RegisterPersisters(EntityPersisterFactory entityPersisterFactory)
    {
        // Register persisters for each entity type
        entityPersisterFactory.Register(new IssuerPersister());
        entityPersisterFactory.Register(new EmissionPersister());
    }
}
```

### ObservableEntityCollection

Collections are wrapped in `ObservableEntityCollection<T>` which provides:

- Automatic change tracking using snapshot-based detection
- Support for Add, Remove, and Update operations
- Detection of entity modifications through property comparison

#### Initializing Collections

```csharp
// Load entities from storage and mark them as Unchanged
Issuers.InitializeWith(loadedIssuers);
```

#### Working with Collections

```csharp
// Add new entity (state: Added)
Issuers.Add(new Issuer { Name = "New Issuer" });

// Modify existing entity (state: Modified after DetectChanges)
issuer.Name = "Updated Name";
Issuers.TrackUpdate(issuer); // Or DetectChanges() will find it

// Remove entity (state: Deleted)
Issuers.Remove(issuer);
```

## Entity Persistence

### IEntityPersister Interface

Each entity type requires a persister that implements `IEntityPersister<TEntity>`:

```csharp
public class IssuerPersister : IEntityPersister<Issuer>
{
    public async Task PersistAddedAsync(Issuer entity, CancellationToken cancellationToken = default)
    {
        // Save new entity to file
        JsonFile<JIssuer> file = new(entity.Id)
        {
            Data = entity.ToJsonEntity()
        };
        await file.SaveAsync(cancellationToken);
    }

    public async Task PersistModifiedAsync(Issuer entity, CancellationToken cancellationToken = default)
    {
        // Update existing entity file
        JsonFile<JIssuer> file = new(entity.Id)
        {
            Data = entity.ToJsonEntity()
        };
        await file.SaveAsync(cancellationToken);
    }

    public async Task PersistDeletedAsync(Issuer entity, CancellationToken cancellationToken = default)
    {
        // Delete entity file
        JsonFile<JIssuer> file = new(entity.Id);
        if (file.Exists())
            file.Delete();
        await Task.CompletedTask;
    }
}
```

### Committing Changes

```csharp
// Detect changes and persist to file system
await dbContext.CommitChangesAsync(cancellationToken);
```

The `CommitChangesAsync` method:
1. Discovers all `ObservableEntityCollection` properties using reflection
2. Gets pending changes from each collection
3. Calls the appropriate persister method based on entity state
4. Commits changes in the collection (marks entities as Unchanged)

## Storage Crawler

The `StorageCrawler` class discovers and maps the file system structure:

```csharp
StorageCrawler crawler = new(connectionString);
crawler.Open();

// Access discovered documents
List<DocumentMetadata> documents = crawler.Items;
```

### DocumentMetadata

Each discovered document contains:

- **TypeId**: The entity type identifier (from filename)
- **Directories**: List of directory names from parent to current
- **Parent**: Reference to parent document (null for root documents)
- **Children**: Collection of child documents

### Hierarchy Rules

1. **Main documents** in a directory become parents to:
   - Child documents in the same directory
   - All documents in subdirectories

2. **Child documents** without a main document in their directory:
   - Are treated as standalone documents
   - Still search subdirectories for children

3. **Directory paths** are relative to the parent document's location

## Best Practices

### 1. File Organization

- Group related entities in subdirectories
- Use main documents (`m-`) for top-level entities
- Use child documents (`c-`) for entities that logically belong to a parent
- Keep directory depth reasonable (3-5 levels maximum)

### 2. Entity Identity

- Use file paths as entity IDs for file-based storage
- Ensure IDs are unique within the database
- Consider using GUIDs for entities that might move between directories

### 3. Change Tracking

- Call `DetectChanges()` before querying for changes if entities were modified
- Use `TrackUpdate()` for explicit change tracking
- Remember that `GetChanges()` automatically calls `DetectChanges()`

### 4. Performance

- Initialize collections with `InitializeWith()` to avoid tracking overhead
- Batch changes before calling `CommitChangesAsync()`
- Use cancellation tokens for long-running operations

### 5. Error Handling

- Implement proper error handling in persisters
- Validate entity data before persistence
- Consider using transactions or backup strategies for critical data

## Example: Complete Workflow

```csharp
// 1. Initialize database
string connectionString = @"C:\Data\BaniDb";
BaniDbContext dbContext = new(connectionString);

// 2. Query entities
Issuer issuer = dbContext.Issuers.FirstOrDefault(x => x.Name == "Romania");

// 3. Modify entity
if (issuer != null)
{
    issuer.Comments = "Updated comments";
}

// 4. Add new entity
Issuer newIssuer = new()
{
    Id = Path.Combine(connectionString, "m-new-issuer.json"),
    Name = "New Country"
};
dbContext.Issuers.Add(newIssuer);

// 5. Remove entity
Issuer oldIssuer = dbContext.Issuers.FirstOrDefault(x => x.Name == "Old");
if (oldIssuer != null)
{
    dbContext.Issuers.Remove(oldIssuer);
}

// 6. Save changes
await dbContext.CommitChangesAsync();
```

## Limitations and Considerations

1. **No Transactions**: File operations are not atomic. Consider implementing backup strategies.

2. **Concurrency**: No built-in concurrency control. Implement locking mechanisms if needed.

3. **Performance**: File I/O is slower than in-memory or database operations. Consider caching strategies.

4. **Query Capabilities**: No SQL-like querying. All queries use LINQ on loaded entities.

5. **Relationships**: Parent-child relationships are inferred from directory structure, not explicitly defined.

6. **Validation**: No built-in validation. Implement validation in persisters or entities.

7. **Schema Evolution**: No automatic migration system. Handle schema changes in persisters.

## Connection String

The connection string is simply a file system path:

```csharp
// Windows
string connectionString = @"C:\Data\BaniDb";

// Linux/Mac
string connectionString = "/home/user/data/banidb";

// Relative path
string connectionString = "./data";
```

The path should point to the root directory of the database.
