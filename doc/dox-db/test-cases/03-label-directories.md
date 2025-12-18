# Test Cases - Label Directories

## Single Label Contains One Document

```
database/
	label1/
		customer-jane/
			dox-data.json
```

`label1` is a label directory, `customer-jane` is a document within that label.

**Expected Behavior:** A label directory (no `dox-data.json`) can contain document directories.

## Single Label Contains Multiple Documents

```
database/
	label1/
		customer-jane/
			dox-data.json
		customer-bob/
			dox-data.json
```

**Expected Behavior:** A label can contain multiple documents.

## Single Label Contains One Document File

```
database/
	customers/
		dox-customer-john.json
```

`customers` is a label directory containing one document file.

**Expected Behavior:** Labels contains the document file.

## Single Label Contains Multiple Document Files

```
database/
	customers/
		dox-customer-john.json
		dox-customer-jane.json
```

`customers` is a label directory containing two document files.

**Expected Behavior:** Labels can contain document files (not just document directories).

## Nested Labels Contains One Document

```
database/
	label1/
		label2/
			customer-jane/
				dox-data.json
```

`label1` and `label2` are nested label directories.

**Expected Behavior:** Labels can be nested, creating a hierarchical categorization system.

## Label Contains Mixed Content

```
database/
	archive/
		dox-customer-old.json
		customer-active/
			dox-data.json
		legacy/
			old-file.txt
		readme.txt
```

`archive` and `legacy` are labels. `archive` contains a document file, a document directory, a label, and an orphan file.

**Expected Behavior:** A label can contain documents, orphan files, and other labels simultaneously.

## Multiple Labels in Root

```
database/
	customers/
		customer-john/
			dox-data.json
	orders/
		order-123/
			dox-data.json
	invoices/
		invoice-001/
			dox-data.json
```

All three directories are labels organizing different types of documents.

**Expected Behavior:** The root can contain multiple label directories.

## Label Inside Document (as child document container)

```
database/
	customer-jane/
		dox-data.json
		image.png
		orders/
			order-12/
				dox-data.json
			order-11/
				dox-data.json
```

`orders` is a label directory inside the `customer-jane` document, containing child documents.

**Expected Behavior:** A label directory inside a document acts as an organizational structure for child documents.

## Empty Label Directory

```
database/
	empty-label/
```

`empty-label` is a label directory with no content.

**Expected Behavior:** An empty directory (no files, no subdirectories) is a label, though it contains nothing.