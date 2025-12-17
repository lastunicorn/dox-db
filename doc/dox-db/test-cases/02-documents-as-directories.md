# IV) Documents as Directories

## One Document Directory in Root

```
database/
	customer-john/
		dox-data.json
```

**Expected Behavior:** Directory containing `dox-data.json` should be recognized as a document.

## Multiple Document Directories in Root

```
database/
	customer-john/
		dox-data.json
	customer-jane/
		dox-data.json
```

**Expected Behavior:** Multiple document directories should each be recognized as separate documents.

## One Child Document

```
database/
	customer-john/
		dox-data.json
		order-123/
			dox-data.json
```

**Expected Behavior:** A document directory can contain child documents. The child directory is also a document because it contains `dox-data.json`.

## Multiple Child Documents

```
database/
	customer-john/
		dox-data.json
		order-123/
			dox-data.json
		order-124/
			dox-data.json
```

**Expected Behavior:** A parent document can contain multiple child documents.

## Deeply Nested Documents

```
database/
	customer-john/
		dox-data.json
		order-123/
			dox-data.json
			shipment-456/
				dox-data.json
				package-789/
					dox-data.json
```

**Expected Behavior:** Documents can be nested multiple levels deep, forming a hierarchy.

## Document Directory Without dox-data.json

```
database/
	customer-john/
		image.png
```

**Expected Behavior:** A directory without `dox-data.json` is not a document, it's a label (even if the name suggests it's a document).