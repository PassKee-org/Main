# PassKee

PassKee is a free, open-source web password manager. Your browser encrypts your vault on your device before anything reaches our servers, and you can export your entire vault back to a standard KeePass (`.kdbx`) file whenever you want.

- Web application: [https://passkee.org/](https://passkee.org/)
- Security architecture: [https://passkee.org/security](https://passkee.org/security)
- About PassKee: [https://passkee.org/about](https://passkee.org/about)
- Changelog: [https://passkee.org/changelog](https://passkee.org/changelog)
- Discord community and support: [https://discord.gg/xxJD3f9yA](https://discord.gg/xxJD3f9yA)
- Issue tracker: [https://github.com/PassKee-org/Main/issues](https://github.com/PassKee-org/Main/issues)
- Email support and security reports: [support@passkee.org](mailto:support@passkee.org)

## What PassKee does

- Your browser encrypts vault entries, folder names, tags, and file attachments locally using `BouncyCastle.Cryptography` (Argon2id key derivation and AES-256-GCM authenticated encryption) before uploading them.
- Each account pairs a Master Password with a client-generated Emergency Secret Key (`PK-XXXX-...`) so a leaked password alone cannot unlock a vault on a new device.
- PassKee never receives or stores your Master Password or Emergency Secret Key, so strict No Remote Reset applies.
- You can import KeePass `.kdbx` databases (KDBX 3 and KDBX 4) and export an encrypted KDBX 4 backup directly in your browser at any time.
- You can import `.csv` password exports from Google Chrome and Chromium-based browsers locally without sending plaintext logins to the server.
- Private share links let you send an encrypted copy of a single item with an expiration timer (1 hour, 1 day, 7 days, or 30 days) and optional one-time view.

## Project layout

PassKee runs on .NET 11 and C# 15 with ASP.NET Core, Blazor WebAssembly, and PostgreSQL:

- `PassKee.Api`: ASP.NET Core REST API host with request/handler dispatching and JWT authentication.
- `PassKee.Api.Shared`: Shared API contracts, DTOs, and route constants.
- `PassKee.Business`: Domain services, DAOs, business rules, and Autofac DI modules.
- `PassKee.Business.Common`: Shared utilities (`CryptoUtils`, `StringUtils`), constants, and domain exceptions.
- `PassKee.Orm`: NHibernate entities and FluentNHibernate mappings using UUID v7 identifiers.
- `PassKee.Migrations`: FluentMigrator database schema migrations for PostgreSQL.
- `PassKee.Web`: Blazor WebAssembly client vault application with Fluxor state management and Tailwind CSS.
- `PassKee.Web.Core`: Shared Razor Class Library for reusable UI components and client cryptography services.
- `PassKee.Web.Server`: ASP.NET Core host serving static SSR public pages and booting the interactive Blazor WebAssembly vault app.
- `PassKee.WorkerServices`: Background queue processors and hosted services.
- `PassKee.Tests.Unit` and `PassKee.Tests.Integration.Api`: xUnit unit and API integration test suites.

## Building and running tests

Build the web host and client bundle:

```bash
dotnet build PassKee.Web.Server/PassKee.Web.Server.csproj
```

Run database migrations (PostgreSQL):

```bash
dotnet run --project PassKee.Migrations
```

Run the full unit and integration test suite:

```bash
dotnet test PassKee.sln
```

## Support and security disclosures

- For questions, bug reports, or feature ideas, join [Discord](https://discord.gg/xxJD3f9yA) or open an issue in the [GitHub issue tracker](https://github.com/PassKee-org/Main/issues).
- For private support, account deletion, or security vulnerabilities, email [support@passkee.org](mailto:support@passkee.org). Send security reports by email so we can investigate and fix them before public disclosure.

## License

Licensed under the Apache License 2.0. See [LICENSE.md](LICENSE.md).
