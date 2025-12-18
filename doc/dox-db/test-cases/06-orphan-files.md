# Test Cases - Orphan Files

## No Documents; One Orphan in Root

```
database/
	file.txt
```

**Expected Behavior:** The file is not part of any document and should be identified as an orphan file.

## No Documents; Multiple Orphans in Root

```
database/
	file.txt
	file.xml
```

**Expected Behavior:** All files should be identified as orphan files not attached to any document.

## No Documents; One Data File in Root

```
database/
	dox-data.json
```

**Expected Behavior:** A lone `dox-data.json` in root (without being named `dox-<type>-<name>.json`) is considered orphan since it's not inside a document directory.

## One Document File; One Orphan in Root

```
database/
	dox-customer-john.json
	file.txt
```

**Expected Behavior:** The document file should be recognized as a document, while the other file remains an orphan.

## One Document Directory; One Orphan in Root

```
database/
	customer-john/
		dox-data.json
	file.txt
```

**Expected Behavior:** The directory with `dox-data.json` is a document, while the root file is an orphan.

## One Document Directory; Multiple Orphans in Root

```
database/
	customer-john/
		dox-data.json
	file.txt
	file.xml
```

**Expected Behavior:** The document directory is recognized, while all root files are identified as orphans.

## One Orphan in Label

```
database/
	label1/
		file.txt
```

**Expected Behavior:** The label directory doesn't contain `dox-data.json`, so the file inside is an orphan within that label.

## Multiple Orphans in Label

```
database/
	label1/
		file.txt
		file.xml
```

**Expected Behavior:** Multiple orphan files can exist within a label directory.

## Orphan in Nested Labels

```
database/
	label1/
		label2/
			file.txt
```

**Expected Behavior:** Orphan files can exist in deeply nested label structures.