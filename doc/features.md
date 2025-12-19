# Dox DB

## I) Features

### Hierarchical Documents

- Documents are represented by directories.
- Data file: `dox-data.json`
  - The document's data is stored in a JSON file inside the document's directory.

### Attachments (files)

- An attachment is any other file stored in the document's directory.

### Backup Files During Update

- When a file is updated, a backup version is stored in the same directory, during the entire write process.
- Extension: `.backup`

### Contracted Documents

- A document, if it does not have any attachments, can be stored as a single file instead of a directory.
- File name: `dox-<type>-<name>.json`

### Labels

- A directory that does not have a data file inside (`dox-data.json`) is considered a label for all its content (other documents).
- Labels can be placed inside other labels, forming nested labels.

## II) Future Feature

- Add new documents
- Delete existing documents