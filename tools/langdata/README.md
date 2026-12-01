# Language data generator

Generates the embedded localized dictionaries and the per-language parity oracle fixtures for
Zxcvbn.NET from the upstream [`zxcvbn-ts`](https://github.com/zxcvbn-ts/zxcvbn) language packs.

## What it produces

- `src/Zxcvbn/Resources/dict.<name>-pt-br.txt.gz` and `dict.<name>-es-es.txt.gz` — the ranked
  word lists (verbatim upstream arrays, joined by `\n`, no trailing newline, gzip level 9). These
  are what the matcher consumes; the C# matcher re-derives the frequency ranks from the order.
- `tests/Zxcvbn.Tests/TestData/oracle_pt_br.json` and `oracle_es.json` — parity fixtures produced
  by running `@zxcvbn-ts/core` configured with `{common + that language}` over a curated corpus
  (`generate.mjs`), so the C# port can be asserted byte-for-byte against the reference
  implementation (`LanguageParityTests`).

## Pinned sources (MIT)

All versions are pinned in `package.json` for reproducibility:

- `@zxcvbn-ts/core` 3.0.4
- `@zxcvbn-ts/language-common` 3.0.4
- `@zxcvbn-ts/language-en` 3.0.2 (harness consistency only; the English resources are not
  regenerated here)
- `@zxcvbn-ts/language-pt-br` 4.1.2
- `@zxcvbn-ts/language-es-es` 4.1.3

> Note: the language packs are versioned independently of core and sit at major 4 while
> `core`/`language-common` are at major 3. This skew is intentional and correct — the packs are
> data-only (word lists + translation strings) with no runtime coupling to the core version. Do
> not "upgrade" the packs to match core; pin them to the versions above and regenerate only
> deliberately, since changing a pack shifts the embedded data and the oracle fixtures together.

## Run

```
cd tools/langdata
npm install
npm run generate
```

Then build and run the test suite to confirm parity on both target frameworks. To add another
language later, add its pack to `package.json` and `LANGUAGES` in `generate.mjs`, add the matching
`ZxcvbnLanguage` enum value and its suffix in `DefaultData.SuffixFor`, add its `ZxcvbnTranslations`
set, and extend the corpus.

`node_modules/` is git-ignored; `package-lock.json` is committed.
