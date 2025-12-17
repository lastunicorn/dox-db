# Test Cases - Documents as Files

## One Document File in Root

```
database/
	dox-customer-john-doe.json
```

File follows pattern: `dox-<type>-<name>.json`

**Expected Behavior:** The file should be recognized as a document with type "customer" and name "john-doe".

## Multiple Document Files in Root

```
database/
	dox-customer-john-doe.json
	dox-customer-jane-smith.json
	dox-order-12345.json
```

**Expected Behavior:** All files should be recognized as separate documents with their respective types and names.

## Document File with Different Types

```
database/
	dox-invoice-2024-001.json
	dox-receipt-2024-002.json
	dox-contract-lease-agreement.json
```

**Expected Behavior:** Documents with different types should be correctly identified and categorized.

## Mixed Document Files and Document Directories

```
database/
	dox-customer-john-doe.json
	customer-jane-smith/
		dox-data.json
```

**Expected Behavior:** Both document files and document directories should coexist and be recognized as separate documents.