# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## Maintenance: annual reference-year release

The scoring reference year is pinned (`Constants.ReferenceYear`) for reproducible parity.
Once per year, cut a release that bumps `ReferenceYear` to the current year and regenerates
the oracle fixtures. `ReferenceYearPinTests.PinIsNotStale` fails the build if the pin falls
more than a year behind, so this step cannot be silently missed.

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
