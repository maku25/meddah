# Meddah

Studio de vidéos courtes IA (pilote v0, mode SIMULATION à 0 €).

- `src/Core/` : règles métier et interfaces, sans package NuGet

- `src/Infrastructure/` : base de données, FFmpeg, stockage, APIs

- `src/Web/` : interface Blazor (Interactive Server) et `/health/`

- `tests/Core.Tests/` : tests xUnit

- `storage/` : médias locaux, ignoré par Git (à créer : `mkdir storage`)

Prérequis : SDK .NET 8.0.424. Commandes, depuis la racine :

`dotnet build` · `dotnet test` · `dotnet run --project src/Web --launch-profile http`
