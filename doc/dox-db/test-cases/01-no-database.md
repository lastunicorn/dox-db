# Test Cases - No Database

## No Root Directory

The root directory does not exist.

**Expected Behavior:** The system should handle the absence of the root directory gracefully, returning an empty database or appropriate error.

## Empty Database (no files)

No files into the database

```
database/
```

**Expected Behavior:** The database exists but contains no documents, labels, or orphan files. Should return an empty collection.