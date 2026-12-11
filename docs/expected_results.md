# Expected Results

## Sample A (`samples/sample_simple.txt`)
Text:
> The cat sat on the mat. The cat is happy!
>
> Is it 3.5 km away? Yes it is.

- Characters (without line breaks): 70
- Words: 18
- Unique words: 12
- Sentences: 4
- Paragraphs: 2
- Top 5 words: is 3, the 3, cat 2, it 2, 3.5 1
- Top 5 with "Ignore common words": cat 2, 3.5 1, away 1, happy 1, km 1
- Average sentence length: 4.50 (18 / 4)
- Average word length: 2.72 (49 / 18)
- Level: Very easy
- Flesch reading ease: not calculated

## Edge Cases (`samples/sample_edge_cases.txt`)
- To be verified by hand and confirmed with Rawan (counts), Salma Ashraf (frequency), and Rowayda (readability).

## Long Sample (`samples/sample_long.txt`)
- Paragraphs: 3
- Words: 165+ (verify exact count by hand with Rawan, Salma Ashraf, and Rowayda)

## Empty File (`samples/empty.txt`)
- Expected behavior: Error message `"The file is empty."`