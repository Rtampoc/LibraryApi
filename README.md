# LibraryApi

`LibraryApi` is an ASP.NET Core Web API with a local SQLite database for managing books and authors.

## Requirements

- .NET 9 SDK
- VS Code with the C# extension

## Project Structure

- `Program.cs`: application startup
- `Data/LibraryContext.cs`: EF Core database context
- `Data/LibrarySeeder.cs`: startup seed data
- `Controllers/`: API endpoints
- `wwwroot/`: simple local dashboard UI
- `Authors.sql`, `Books.sql`, `SeedData.sql`: SQL schema and seed scripts
- `library.db`: local SQLite database file

## How To Run In VS Code

1. Open the project folder in VS Code.
2. Open a terminal in the project root.
3. Run:

```powershell
dotnet restore
dotnet run
```

4. Open the app in your browser using the local URL shown in the terminal.
   The default HTTP URL in `launchSettings.json` is usually `http://localhost:5041`.

## Local Database

The project uses SQLite locally through:

```csharp
options.UseSqlite("Data Source=library.db")
```

When the app starts, it creates the database if needed and seeds starter data automatically.

## Manual SQL Setup

If you want to create and seed the database manually, use these scripts in this order:

1. `Authors.sql`
2. `Books.sql`
3. `SeedData.sql`

These scripts create the related tables and insert the starting records.

## How To Test

You can test the API in any of these ways:

- `LibraryApi.http`
- browser for `GET` endpoints
- Postman
- curl / PowerShell `Invoke-WebRequest`

Example endpoints:

- `GET /api/books`
- `GET /api/books/1`
- `POST /api/books`
- `PUT /api/books/1`
- `DELETE /api/books/1`
- `GET /api/authors`
- `GET /api/authors/1`
- `GET /api/authors/1/books`
- `GET /api/books/summary/total`
- `GET /api/books/summary/genre`
- `GET /api/books/summary/most-recent`
- `GET /api/authors/summary/book-counts`

## Public API Integration

The backend integrates with the public Open Library API.

Endpoint:

- `GET /api/books/{id}/external-match`

What it does:

- loads a local book from SQLite
- sends a request to Open Library using the local title and author
- parses the API response
- returns a combined result with local and external book data

Basic error handling included:

- returns `404` if the local book does not exist
- returns `404` if Open Library has no match
- returns `503` if Open Library cannot be reached

## Build Check

Run:

```powershell
dotnet build
```

If you already have the app running and the output executable is locked, you can build to a separate folder:

```powershell
dotnet build .\LibraryApi.csproj -o artifacts\out
```
