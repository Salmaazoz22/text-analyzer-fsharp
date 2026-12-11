# Expected Test Results

## Sample A: `samples/sample_simple.txt`
- Characters (without line breaks): `70`
- Words: `18`
- Unique words: `12`
- Sentences: `4`
- Paragraphs: `2`
- Readability level: `Very easy`
- Top word (ignoring stop words): `cat`

## Sample B: `samples/sample_edge_cases.txt`
- Words: `27`
- Sentences: `4`
- Paragraphs: `2`

## Sample C: `samples/sample_long.txt`
- Words: `LONG_WORDS`
- Sentences: `LONG_SENTENCES`
- Paragraphs: `LONG_PARAGRAPHS`
- Top words count: `5`

## Sample D: `samples/empty.txt`
- Characters: `0`
- Words: `0`
- Sentences: `0`
- Paragraphs: `0`
- Readability level: `N/A`
- `TextInput.loadTextFile` result: `Error "The file is empty."`
- Report output for empty word list: contains `"No words found."`