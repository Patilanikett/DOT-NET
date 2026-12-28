# Infoway ShoeWorld — updated project

## Stack
ASP.NET Core MVC (.NET 10), C#, Entity Framework Core and MySQL.

## Features included
- Responsive storefront and featured product home page
- Product catalogue, search and category filtering
- Product details and product create/edit/delete screens
- Category create/edit/delete screens
- Session-based shopping bag with quantity update and removal
- Demo checkout form (does not process payments or persist orders)
- Shared repository and service layers

## Run locally
1. Install the .NET 10 SDK and MySQL Server.
2. Create a MySQL database named `ShoeWorldDb` (or let the migration create it).
3. Edit `Infoway.ShoeWorld.UI1/appsettings.json` and replace `CHANGE_ME` with your MySQL password.
4. From the `Infoway.ShoeWorld` folder run:
   ```bash
   dotnet restore
   dotnet ef database update --project Infoway.ShoeWorld.Dal --startup-project Infoway.ShoeWorld.UI1
   dotnet run --project Infoway.ShoeWorld.UI1
   ```
5. Open the localhost URL printed in the terminal.

## Important notes
- The original solution targets .NET 10. Install .NET 10 SDK (not Python) to build it.
- The provided connection string is a local development example. Never commit a real production password.
- Checkout is intentionally a demo only. Add authentication, order persistence, inventory reservation, payment gateway integration, validation, and admin authorization before production use.
- Existing migration files are retained. If the migration provider/model differs from your local MySQL version, review/regenerate migrations before applying.
