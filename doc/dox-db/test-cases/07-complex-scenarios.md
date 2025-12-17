# Test Cases - Complex Scenarios

## Mixed Root Content

```
database/
	dox-customer-alice.json
	customer-bob/
		dox-data.json
	customers/
		customer-charlie/
			dox-data.json
	readme.txt
```

Document file, document directory, label with document, and orphan file coexist.

**Expected Behavior:** The root can contain a mix of document files, document directories, labels, and orphan files.

## Deep Hierarchy with All Elements

```
database/
	companies/
		active/
			company-acme/
				dox-data.json
				logo.png
				employees/
					dox-employee-john.json
					dox-employee-jane.json
				projects/
					project-alpha/
						dox-data.json
						notes.txt
	archive/
		old-data.txt
```

Multiple nested labels with documents, attachments, child documents, and orphan files.

**Expected Behavior:** Complex nested structures with documents, labels, attachments, and orphans at various levels.

## Label and Document with Same Parent

```
database/
	customer-john/
		dox-data.json
		active-orders/
			order-1/
				dox-data.json
		order-2/
			dox-data.json
```

`active-orders` is a label, `order-2` is a direct child document.

**Expected Behavior:** A document directory can contain both label directories and child documents at the same level.

## Document File Adjacent to Directory with Similar Name

```
database/
	dox-customer-john.json
	customer-john/
		dox-data.json
```

Both are separate documents: one as a file, one as a directory.

**Expected Behavior:** A document file and a directory (document or label) can have similar names and coexist.

## Multiple Attachment Types in Nested Documents

```
database/
	customer-john/
		dox-data.json
		customer-photo.jpg
		order-123/
			dox-data.json
			invoice.pdf
			receipt.pdf
			payment/
				dox-data.json
				transaction.xml
```

Each document level has its own attachments.

**Expected Behavior:** Each document in a hierarchy can have its own attachments.

## Labels Only (No Documents)

```
database/
	category1/
		subcategory1/
		subcategory2/
	category2/
```

All directories are labels, no documents exist.

**Expected Behavior:** The database can contain only label directories without any documents.

## Mixed Labels and Orphans

```
database/
	archive/
		2023/
			old-file.txt
		2024/
			another-file.pdf
		readme.txt
```

`archive`, `2023`, and `2024` are labels containing orphan files.

**Expected Behavior:** Labels can contain orphan files at various levels.
