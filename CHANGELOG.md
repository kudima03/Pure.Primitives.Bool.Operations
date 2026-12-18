# Changelog

All notable changes to Pure.Primitives.Bool.Operations are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [1.0.0] — 2026-12-18

### Changed
- **Breaking:** `Equals` now throws `NotSupportedException` on every type, as
  `GetHashCode` and `ToString` already did. Previously, two instances built
  from equal values could silently compare as different. This also affects
  `==` and `!=` between two different instances of the same concrete type, and
  `x == null` on a non-null variable of a concrete type. Compare `BoolValue`
  instead, and use `x is null`.

## [0.6.0] — 2026-11-11

### Added
- Package now also targets `net11.0`.

### Changed
- Updated `Pure.Primitives` dependency to the .NET 11 release (Abstractions 4.4.0).

## [0.5.1] — 2026-09-18

- Maintenance release: removed the `Microsoft.NET.ILLink.Tasks` build-time
  package reference, enabled package validation, and bumped test
  dependencies.

## [0.5.0] — 2025-11-18

### Changed
- Package now multi-targets `net7.0`, `net8.0`, `net9.0`, and `net10.0`
  (previously `net9.0` only).

## [0.4.0] — 2025-11-02

### Changed
- **Breaking:** `BoolValue` is now a public property on `And`, `Or`, `Xor`,
  `Not`, `BitwiseAnd`, `BitwiseOr`, `EqualCondition`, and `NotEqualCondition`,
  instead of being accessible only through an explicit `IBool` interface
  implementation. Code that accessed it via an `IBool`-typed reference
  continues to work unchanged.

## [0.3.0] — 2025-11-02

### Changed
- Package now declares `IsAotCompatible=true`, marking it Native AOT
  compatible.

## [0.2.0] — 2025-06-03

### Added
- **`EqualCondition`** — true when all supplied `IBool` parameters evaluate
  to the same value.
- **`NotEqualCondition`** — true when the supplied `IBool` parameters do not
  all evaluate to the same value.

### Changed
- **Breaking:** `IBool.Value` renamed to `IBool.BoolValue` on all operation
  types (`And`, `Or`, `Xor`, `Not`, `BitwiseAnd`, `BitwiseOr`), following the
  corresponding rename in `Pure.Primitives.Abstractions`.

## [0.1.1] — 2025-05-26

- Maintenance release: dependency and build updates.

## [0.1.0] — 2025-05-25

### Added
- Initial release of boolean composition primitives implementing `IBool`:
  **`And`**, **`Or`**, **`Xor`**, **`Not`**, **`BitwiseAnd`**,
  **`BitwiseOr`**.
