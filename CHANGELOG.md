# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.3.0

### Added

- Portuguese (pt-BR) and Spanish language support, selectable via the new `ZxcvbnOptions.Language`
  property (`ZxcvbnLanguage.English` (default), `PortugueseBrazil`, `Spanish`). Selecting a
  language localizes the feedback warnings, suggestions and crack-time strings **and** swaps in
  that language's ranked dictionaries (common words, first/last names, Wikipedia terms and the
  calendar/number word lists). The language-independent common password and diceware lists are
  always included. English is the default and is unchanged. Requested by @gumbarros (#1).
- The localized dictionaries and the per-language parity oracle fixtures are generated from the
  pinned upstream `@zxcvbn-ts/language-pt-br` and `@zxcvbn-ts/language-es-es` packs by a committed
  tool (`tools/langdata`); the Portuguese and Spanish results are verified byte-for-byte against
  the zxcvbn-ts reference implementation (`LanguageParityTests`).

### Changed

- Feedback dictionary-name routing now mirrors zxcvbn-ts exactly: the common-password, surname
  and user-input lists are matched by exact name and Wikipedia/first-name lists by substring, so
  localized surname lists correctly receive no "name" warning (as upstream intends). Built-in
  English behavior is unchanged, but a **custom** dictionary whose name merely contained
  `passwords`, `names` or `userInputs` previously produced the corresponding warning and no longer
  does (it still produces capitalization, reverse and l33t suggestions).

### Notes

- Spanish feedback is full Spanish; its name/word lists are sourced from European Spanish (es-ES)
  data, as there is no Mexico-specific (es-MX) list upstream.

## 0.2.0

### Added

- .NET 10 support: the package now multi-targets `net8.0` and `net10.0`. Existing .NET 8 consumers are unaffected.

## Maintenance: annual reference-year release

The scoring reference year is pinned (`Constants.ReferenceYear`) for reproducible parity.
Once per year, cut a release that bumps `ReferenceYear` to the current year and regenerates
the oracle fixtures. `ReferenceYearPinTests.PinIsNotStale` fails the build if the pin falls
more than a year behind, so this step cannot be silently missed.

## [0.1.1] - 2026-08-07

### Changed

- Scoped the README parity claim to ASCII and common Unicode. The claim now excludes the one
  class of characters whose Unicode case-fold changes string length (`İ` U+0130; the
  `ﬀ ﬁ ﬂ ﬃ ﬄ ﬅ ﬆ` ligatures; `ŉ` U+0149; `ẞ` U+1E9E), where .NET's invariant case-fold keeps
  length 1 but JavaScript expands it, corrupting zxcvbn-ts's own index mapping so the two
  diverge. No scoring, matching or case-fold behavior changed.
- Corrected the committed-fixture count phrasing: the differential covered over twelve thousand
  passwords at development time; 1,508 of those are committed as oracle fixtures.

### Added

- Pinned regression (`CaseFoldDivergenceTests`) that freezes the port's current score, guesses
  and match sequence on the length-changing case-fold inputs, documenting that the port
  intentionally does not reproduce the reference's index-corruption behavior.
- Culture-parameterized parity tests (`CultureParityTests`) that assert score and match-sequence
  invariance across tr-TR and de-DE against the invariant-culture run.
- End-to-end tests (`ValidatorEndToEndTests`) for the README `IPasswordValidator` sample,
  driving `ValidateAsync` through accept, reject and null-password paths.

## [0.1.0] - 2026-08-05

### Added

- Initial release. A faithful port of the zxcvbn-ts 4.x password strength
  estimation algorithm to .NET.
- Matchers: dictionary (with reversed and l33t variants), spatial (keyboard
  walks), repeat, sequence, regex (recent years), date, separator and word
  sequence.
- Minimum-guess dynamic-programming search (`most_guessable_match_sequence`).
- Score 0 to 4, guess counts, four crack-time scenarios with human-readable
  strings, full match sequence and actionable feedback.
- Custom user inputs, dictionaries, l33t tables and keyboard graphs via
  `ZxcvbnOptions`.
- Embedded, compressed default dictionaries from `@zxcvbn-ts/language-common`
  and `@zxcvbn-ts/language-en`, and the six default keyboard adjacency graphs.
