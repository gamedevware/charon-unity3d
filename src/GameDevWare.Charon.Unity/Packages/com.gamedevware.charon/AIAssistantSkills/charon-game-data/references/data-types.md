# Values of data types

`DataType` of a property in the result of `get_schema`, and how to write its value in a document.

| DataType | Name | Example |
|---|---|---|
| 0 | Text | `"Sword"` |
| 1 | LocalizedText | `{"en-US": "Sword", "fr-FR": "Épée"}` |
| 5 | Logical | `true` |
| 8 | Time | Read an existing document for the format |
| 9 | Date | Read an existing document for the format |
| 12 | Number | `1.5` |
| 13 | Integer | `10` |
| 18 | PickList | A number, one of values in `Specification` of the property |
| 19 | MultiPickList | A number, sum of flags in `Specification` of the property |
| 22 | Document | An embedded document: `{"Id": "Stats1", "Health": 10}` |
| 23 | DocumentCollection | `[{"Id": "Armor1", "Dodge": 5}]` |
| 28 | Reference | `{"Id": "RareAntique"}` |
| 29 | ReferenceCollection | `[{"Id": "RareAntique"}, {"Id": "Ruby"}]` |
| 35 | Formula | Stored as an expression tree. Copy it from an existing document, or ask the user to edit it in the Charon editor |

`Requirement`: 0 - can be null, 2 - can't be null, 3 - can't be empty.
`Uniqueness`: 0 - not unique, 1 - unique among all documents of the schema, 2 - unique in its collection.

For LocalizedText, use the languages which existing documents have. Don't drop translations: send all languages of the property.
