# MyApp — Razor Pages + REST API + SQL Server

## What's included
- **MyApp.Api** — ASP.NET Core Web API (EF Core + SQL Server), full CRUD for a sample `Product` entity, Swagger UI enabled.
- **MyApp.Web** — Razor Pages front end that calls the API over HTTP and displays the product list.

## Setup in Visual Studio 2026
1. Extract this folder anywhere (e.g. `C:\Projects\MyApp`).
2. Double-click **MyApp.sln** to open the solution in Visual Studio.
3. Visual Studio will restore NuGet packages automatically (needs internet access). If it doesn't, right-click the solution → **Restore NuGet Packages**.

## Point it at your SQL Server instance
Open `MyApp.Api/appsettings.json` and check the connection string:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=MyAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

- Open **SSMS**, check the server name in the connection dialog (often just `.`, `localhost`, or `localhost\SQLEXPRESS`).
- Update `Server=` to match. If you use SQL auth instead of Windows auth, replace `Trusted_Connection=True` with `User Id=...;Password=...;`.

## Create the database
Open **Package Manager Console** in Visual Studio (Tools → NuGet Package Manager → Package Manager Console), set the **Default project** dropdown to `MyApp.Api`, then run:

```powershell
Add-Migration InitialCreate
Update-Database
```

This creates `MyAppDb` with a `Products` table and seeds two sample rows (Widget, Gadget). You can verify it in SSMS afterward.

## Run both projects together
1. Right-click the **solution** → **Set Startup Projects**.
2. Choose **Multiple startup projects**, set both `MyApp.Api` and `MyApp.Web` to **Start**.
3. Press **F5**.

- `MyApp.Api` launches Swagger at `https://localhost:7200/swagger` — test the REST endpoints there.
- `MyApp.Web` launches at `https://localhost:7100/` — the Index page fetches and lists products from the API.

## If the front end shows "No products found"
- Confirm `MyApp.Api` is actually running (check its Swagger page loads).
- Confirm the ports in `MyApp.Web/appsettings.json` (`ApiBaseUrl`) match `MyApp.Api/Properties/launchSettings.json`.
- Check the CORS origins list in `MyApp.Api/Program.cs` matches the URL `MyApp.Web` is actually running on.

## Next steps
- Rename `Product` to your real entity (update `Models/Product.cs` in both projects, `AppDbContext`, and `ProductsController`).
- Add more Razor Pages (Create/Edit/Delete) that POST/PUT/DELETE to the API.
- Add authentication if this API will be exposed beyond localhost.
