# StangaNetLib.Money

[![.NET CI](https://github.com/StangaNet/StangaNetLib.Money/actions/workflows/main.yml/badge.svg)](https://github.com/StangaNet/StangaNetLib.Money/actions/workflows/main.yml)
![NuGet](https://img.shields.io/badge/nuget-2.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)

Safe monetary primitives for .NET. Amounts live as **integer minor units** (cents) — never `float`/`double`. Failures surface as `Result` / `Result<T>` from [`StangaNetLib.Core`](https://github.com/StangaNet/StangaNetLib.Core).

## Installation

Hosted on **GitHub Packages**:

```xml
<PackageReference Include="StangaNetLib.Money" Version="2.0.0" />
```

## Supported frameworks

| Package version | Target frameworks | Status |
|---|---|---|
| 2.x | `net10.0`, `net11.0` | Active |
| 1.x (last: 1.0.0) | `net8.0`, `net9.0`, `net10.0` | Deprecated — no further updates, including security fixes |

.NET 8 and .NET 9 reached end of support on November 10, 2026. Projects that still target them can keep using `StangaNetLib.Money` 1.0.0; every new release targets .NET 10 and .NET 11 only.

See [CHANGELOG.md](./CHANGELOG.md) for release history.

## How it's built

The 1.x line of this library was written by hand. From 2.0.0, it is developed together with several AI models (cloud-hosted and locally-run), and every change is reviewed by the maintainer before a release.

The 2.x line is an experimental environment: Semantic Versioning is respected, but the library is not guaranteed for critical production use. See [AI in StangaNet development](https://github.com/StangaNet/.github/blob/main/AI.md).

## Core Components

| Namespace | Components | Purpose |
|---|---|---|
| `StangaNetLib.Money.ValueObjects` | `Money` | Minor-unit value object with EUR-first arithmetic |

## Quick Start

```csharp
var price = Money.FromDecimal(12.34m).Value!;          // 1234 cents EUR
var tax = price.Multiply(0.22m).Value!;
var total = price.Add(tax).Value!;

var shares = total.Allocate(3).Value!;                 // remainder to first shares
Console.WriteLine(total.Format());                     // it-IT currency format
```

## Design notes

- **No floating point** for amounts; storage is `long` minor units.
- **Primary currency: EUR.** Other ISO 4217 codes are allowed but arithmetic across currencies fails with a validation `Result`.
- **No FX / exchange rates** in v1.
- Allocate / split never loses cents (remainder assigned to earliest shares).

## License

Apache-2.0. See [LICENSE](./LICENSE).
