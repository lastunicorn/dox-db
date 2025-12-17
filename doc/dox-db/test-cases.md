# Dox DB - Test Cases

## I) No Database

### No Root Directory

The root directory does not exist.

### Empty Database (no files)

No files into the database

```
database/
```

## II) Orphan Files

### No Documents; One Orphan in Root

```
database/
	file.txt
```

The file is considered orphan, not attached to any document.

### No Documents; Multiple Orphans in Root

```
database/
	file.txt
	file.xml
```

The existing files are orphan files, not attached to any document.

### No Documents; One Data File in Root

```
database/
	dox-data.json
```

`dox-data.json` is considered orphan file, not attached to any document.

### One Document in Root; One Orphan in Root

```
database/
	customer-john/
		dox-data.json
	file.txt
```

`file.txt` is considered orphan, not attached to any document.

### One Document in Root; Multiple Orphans in Root

```
database/
	customer-john/
		dox-data.json
	file.txt
	file.xml
```

The root files are orphan files, not attached to any document.

### One Orphan in Label

```
database/
	label1/
		file.txt
```

### Multiple Orphans in Label

```
database/
	label1/
		file.txt
		file.xml
```

## III) Documents

### One Document in Root

```
database/
	customer-john/
		dox-data.json
```

### Multiple Documents in Root

```
database/
	customer-john/
		dox-data.json
	customer-jane/
		dox-data.json
```

### One Child Document

```
database/
	customer-john/
		dox-data.json
		order-123/
			doc-data.json
```

### Multiple Child Documents

```
database/
	customer-john/
		dox-data.json
		order-123/
			doc-data.json
		order-124/
			doc-data.json
```

## IV) Attachments

### One Attachment

```
database/
	customer-john/
		dox-data.json
		file1.xml
```

`file1.xml` is an attached file to document `customer-john`

### Multiple Attachments

```
database/
	customer-john/
		dox-data.json
		file1.xml
		file2.txt
```

