# Test Cases - Attachments

## One Attachment

```
database/
	customer-john/
		dox-data.json
		file1.xml
```

`file1.xml` is an attached file to document `customer-john`

**Expected Behavior:** Files in a document directory (other than `dox-data.json` and subdirectories) are attachments to that document.

## Multiple Attachments

```
database/
	customer-john/
		dox-data.json
		file1.xml
		file2.txt
```

`file1.xml` and `file2.txt` are attached files to document `customer-john`

**Expected Behavior:** A document can have multiple attached files.

## Multiple Attachments with Various Extensions

```
database/
	customer-john/
		dox-data.json
		invoice.pdf
		signature.png
		contract.docx
		data.csv
```

All files except `dox-data.json` are attachments.

**Expected Behavior:** Attachments can have any file extension.

## Document with Attachment and Child Document

```
database/
	customer-john/
		dox-data.json
		photo.jpg
		order-123/
			dox-data.json
```

`photo.jpg` is an attachment, `order-123` is a child document.

**Expected Behavior:** A document can have both attachments and child documents.

## Document with Multiple Attachments and Multiple Child Documents

```
database/
	customer-john/
		dox-data.json
		photo.jpg
		contract.pdf
		order-123/
			dox-data.json
			invoice.pdf
		order-124/
			dox-data.json
```

**Expected Behavior:** Complex document structures with both attachments and multiple child documents should be supported.