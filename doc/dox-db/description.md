# Dox DB

## Documents as files

The simplest way of storing a document is just a file.

```
database/
	dox-customer-john-doe.json
```

File naming pattern: `dox-<type>-<name>.json`

- `type` - specify the type of the content. Used to deserialize the content.
- `name` - the name of the document.

## Documents as Directories

Store documents as directories when they contain any other additional files like attached files, child documents, label directories, etc...

```
database/
	customer-john-doe/
		dox-data.json
		image.png
		order-345/
			dox-data.json
		order-321/
			dox-data.json
```

A directory is considered a document directory when it contains the `dox-data.json` file.

## Label Directories

If a directory does not contain a data file, the directory is considered a label. The label is applied on its children (document directories, other labels, orphan files, etc...).

```
database/
	label1/
		customer-jane/
			dox-data.json
			image.png
			orders/
				order-12/
					dox-data.json
				order-11/
					dox-data.json
```

`label1` and `orders` are labels.

## Orphan Files

Files (other than the `dox-data.json` file) that exists in places other than a document directory are considered orphan.

Examples:

- files present in the root of the database.
- files present in a label directory.