# JFileDb Database Manual

## Introduction

This manual provides instructions for manually creating and populating a JFileDb database. JFileDb is a file-based database system that stores data as JSON files organized in a directory structure.

## Database Location

The database consists of a root directory that contains all your data. Choose a location on your file system:

**Examples:**

- Windows: `C:\Data\MyDatabase`
- Linux/Mac: `/home/user/data/mydatabase`
- Relative path: `./data`

## File Naming Rules

### Main Document Files

Main documents represent primary entities and use the prefix `m-`:

**Format:** `m-{entity-type}.json`

**Examples:**

- `m-issuer.json`
- `m-emission.json`
- `m-customer.json`
- `m-product.json`

**Rules:**

- Must start with `m-` prefix
- Must end with `.json` extension
- The `{entity-type}` should be a descriptive identifier (e.g., issuer, emission, coin)
- Use lowercase or camelCase for entity types
- Avoid spaces and special characters in entity type names

### Child Document Files

Child documents represent entities that belong to a parent and use the prefix `c-`:

**Format:** `c-{entity-type}.json`

**Examples:**
- `c-banknote.json`
- `c-coin.json`
- `c-address.json`
- `c-contact.json`

**Rules:**
- Must start with `c-` prefix
- Must end with `.json` extension
- Same naming conventions as main documents
- Can be placed in the same directory as parent documents or in subdirectories

### Invalid Files

Files that do NOT match these patterns will be **ignored**:
- `invalid-file.json` (no prefix)
- `m-issuer.txt` (wrong extension)
- `m-issuer.xml` (wrong extension)
- `issuer.json` (no prefix)
- `main-issuer.json` (wrong prefix)

## JSON File Content

Each file must contain valid JSON data. At minimum, an empty JSON object is required:

```json
{}
```

### Example Content Structures

#### Simple Entity
```json
{
  "Name": "Romania",
  "Comments": "National Bank of Romania"
}
```

#### Entity with Multiple Properties
```json
{
  "Name": "First Leu",
  "StartYear": 1867,
  "EndYear": 1890,
  "Comments": "First monetary system"
}
```

#### Entity with Nested Objects
```json
{
  "DisplayName": "5 Lei Coin",
  "Value": 5.0,
  "Unit": "lei",
  "IssueDate": "2005-07-15T00:00:00",
  "Obverse": {
    "Description": "National coat of arms",
    "ImagePath": "images/obverse.jpg"
  },
  "Reverse": {
    "Description": "Denomination",
    "ImagePath": "images/reverse.jpg"
  }
}
```

## Directory Structure Patterns

### Pattern 1: Flat Structure

All documents in the root directory:

```
database/
??? m-issuer.json
??? m-emission.json
??? m-coin.json
```

**Use case:** Small databases with few entities

### Pattern 2: Simple Hierarchy

Main documents with subdirectories for related entities:

```
database/
??? m-issuer.json
??? romania/
    ??? m-emission.json
    ??? m-coin.json
```

**Use case:** Organizing entities by category or country

### Pattern 3: Deep Hierarchy

Multiple levels of subdirectories:

```
database/
??? m-issuer.json
??? romania/
    ??? m-emission.json
    ??? first-leu/
        ??? m-coin.json
        ??? series-1867/
            ??? m-banknote.json
```

**Use case:** Complex categorization (e.g., country ? currency ? series)

### Pattern 4: Co-located Children

Parent with child documents in the same directory:

```
database/
??? m-issuer.json
??? c-emission.json
??? c-contact.json
```

**Use case:** When child entities don't need their own subdirectories

### Pattern 5: Mixed Structure

Combination of all patterns:

```
database/
??? m-issuer.json
??? c-contact.json              # Co-located child
??? romania/
    ??? m-emission.json
    ??? c-banknote.json         # Co-located child
    ??? first-leu/
        ??? m-coin.json
        ??? series-1867/
            ??? m-banknote.json
            ??? c-specimen.json
```

**Use case:** Large, complex databases with varied relationships

## Parent-Child Relationships

### Automatic Relationship Detection

The database automatically establishes parent-child relationships based on directory structure:

1. **Main documents** in a directory become parents to:
   - All child documents (`c-*`) in the same directory
   - All documents in subdirectories (both main and child documents)

2. **Child documents** without a main document in their directory:
   - Are treated as standalone documents
   - Can still have their own subdirectories with child documents

### Example: Understanding Relationships

```
database/
??? m-country.json              # Root-level main document
??? c-region.json               # Child of m-country.json (same directory)
??? europe/
    ??? m-country.json          # Child of root m-country.json (subdirectory)
    ??? romania/
        ??? m-issuer.json       # Child of europe/m-country.json
        ??? c-branch.json       # Child of m-issuer.json (same directory)
        ??? first-leu/
            ??? m-coin.json     # Child of m-issuer.json (subdirectory)
```

**Relationships:**
- `c-region.json` ? parent: `m-country.json` (root)
- `europe/m-country.json` ? parent: `m-country.json` (root)
- `europe/romania/m-issuer.json` ? parent: `europe/m-country.json`
- `c-branch.json` ? parent: `europe/romania/m-issuer.json`
- `first-leu/m-coin.json` ? parent: `europe/romania/m-issuer.json`

## Directory Naming Best Practices

1. **Use descriptive names:**
   - ? `romania`, `first-leu`, `series-1867`
   - ? `dir1`, `temp`, `x`

2. **Use lowercase or kebab-case:**
   - ? `first-leu`, `national-bank`, `series1`
   - ?? `First-Leu` (works but inconsistent)

3. **Avoid special characters:**
   - ? `first-leu`, `series-1867`
   - ? `first@leu`, `series#1`, `data*files`

4. **Keep names concise:**
   - ? `romania`, `bnr`, `series1`
   - ?? `national-bank-of-romania-central-institution`

## File Organization Tips

### Organize by Geography
```
database/
??? m-world.json
??? europe/
?   ??? m-region.json
?   ??? romania/
?       ??? m-country.json
??? asia/
    ??? japan/
        ??? m-country.json
```

### Organize by Time Period
```
database/
??? m-issuer.json
??? 19th-century/
    ??? m-emission.json
    ??? 1867-1890/
        ??? m-coin.json
```

### Organize by Category
```
database/
??? m-catalog.json
??? coins/
?   ??? m-coin.json
??? banknotes/
    ??? m-banknote.json
```

## Maintenance

### Adding New Entities

1. Determine if entity should be main (`m-`) or child (`c-`)
2. Choose appropriate directory location
3. Create JSON file with proper naming
4. Populate with valid JSON data

### Updating Entities

1. Open the JSON file in a text editor
2. Modify the desired properties
3. Save the file ensuring valid JSON syntax

### Deleting Entities

1. Delete the JSON file
2. If directory becomes empty, optionally remove it
3. Be aware that deleting a main document may orphan its children

### Reorganizing Structure

1. Move files to new directories as needed
2. Maintain proper naming conventions
3. Remember that moving files changes parent-child relationships

## Quick Reference

### Valid File Names
- `m-{type}.json` - Main document
- `c-{type}.json` - Child document

### Directory Structure
- Use subdirectories to create hierarchy
- Co-locate children with parents when appropriate
- Keep structure logical and organized

### JSON Format
- Valid JSON syntax required
- UTF-8 encoding
- Indented for readability (optional but recommended)

### Relationships
- Main documents in a directory = parents to same-directory children
- Main documents = parents to all subdirectory documents
- Child documents without main parent = standalone documents

## Getting Help

When troubleshooting:

1. **Check file names:** Verify m-/c- prefix and .json extension
2. **Validate JSON:** Use online JSON validators
3. **Check file encoding:** Ensure UTF-8 encoding
4. **Verify structure:** Ensure directories follow valid patterns
5. **Review examples:** Compare with examples in this manual

## Appendix: Complete Example Database

```
mydatabase/
??? m-issuer.json
?   {
?     "Name": "National Bank of Romania",
?     "Comments": "Central Bank"
?   }
??? c-contact.json
?   {
?     "Email": "info@bnr.ro",
?     "Phone": "+40 21 312 4475"
?   }
??? romania/
    ??? m-emission.json
    ?   {
    ?     "Name": "First Leu",
    ?     "StartYear": 1867,
    ?     "EndYear": 1890
    ?   }
    ??? first-leu/
        ??? m-coin.json
        ?   {
        ?     "DisplayName": "5 Lei",
        ?     "Value": 5.0,
        ?     "Unit": "lei",
        ?     "Year": 1867,
        ?     "Substance": "Silver"
        ?   }
        ??? c-banknote.json
            {
              "DisplayName": "100 Lei",
              "Value": 100.0,
              "Unit": "lei",
              "Year": 1877
            }
```

This example demonstrates:
- Root-level main document (`m-issuer.json`)
- Co-located child document (`c-contact.json`)
- Subdirectory with main document (`romania/m-emission.json`)
- Nested subdirectory with multiple documents
- Various JSON content structures
