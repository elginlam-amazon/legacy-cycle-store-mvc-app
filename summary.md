# Migration Summary: AdventureWorksMVC — .NET 4.5 → .NET 10

## Result
**`dotnet build` exits with code 0 — 0 errors, 0 warnings.**

---

## Changes Made

### Project File
- Replaced the legacy verbose MSBuild `.csproj` with an SDK-style project (`Microsoft.NET.Sdk.Web`) targeting `net10.0`.
- Removed all `<Reference>` to System.Web.*, EntityFramework 5, legacy MVC/WebApi/WebPages packages.
- Added `Microsoft.EntityFrameworkCore.SqlServer 10.0.11` and `Microsoft.EntityFrameworkCore.Design 10.0.11`.
- Added `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation 10.0.0` for development-time Razor compilation.
- Set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>` to avoid duplicate attribute errors with the existing `Properties/AssemblyInfo.cs`.
- Excluded legacy EDMX/T4 template files (`CycleModel.edmx`, `*.tt`, `CycleModel.Designer.cs`, `CycleModel.cs`) from compilation.

### Application Startup
- Created `Program.cs` to replace `Global.asax.cs` and all `App_Start/` classes.
- Configures MVC with `AddControllersWithViews()` and runtime Razor compilation.
- Registers `CYCLE_STOREEntities` as an EF Core DbContext via DI (`AddDbContext`).
- Reads the connection string from `appsettings.json` (`ConnectionStrings:CYCLE_STOREEntities`).
- Sets `Common.ConnectionString` static field for legacy static data access pattern.
- Replaces `customErrors` with `UseStatusCodePagesWithRedirects("/Error/Default")`.
- Route: `{controller=Home}/{action=Default}/{id?}` (same as original `RouteConfig`).

### Configuration
- Created `appsettings.json` and `appsettings.Development.json` (replaces `Web.config`).
- Connection string migrated from EF6 metadata format to a plain SQL Server connection string. **Update the Server/credentials before deployment.**

### Entity Framework: EF6 EDMX → EF Core Code-First
- Completely rewrote `Business/CycleModel.Context.cs` as a proper EF Core `DbContext` (`CYCLE_STOREEntities`).
- The `OnConfiguring` fallback uses `Common.ConnectionString` to support the existing static `Common.DataEntities` accessor pattern.
- `OnModelCreating` maps all three entities to the `Production` schema (`Production.Product`, `Production.ProductCategory`, `Production.ProductSubcategory`, `Production.ProductDescription`).
- Added explicit relationship configuration for `Product → ProductSubcategory` (optional FK) and `ProductSubcategory → ProductCategory`.

### Entity Classes
- `Product.cs`: Updated to use nullable reference types (`string?`, `decimal?`); added `ProductSubcategory?` navigation property required by `ProductManager` queries.
- `ProductCategory.cs`: Updated nullable annotations; collection initialised in constructor.
- `ProductSubcategory.cs`: Updated nullable annotations; added `ICollection<Product> Products` navigation collection.
- Created `ProductDescription.cs`: New entity mapping `Production.ProductDescription` table (previously referenced in `ProductManager.GetProductDesc` but missing from the original EDMX context).

### Business Layer
- `Common.cs`: Added `public static string ConnectionString` property set at startup; `DataEntities` getter continues to create a new instance (backed by `OnConfiguring` reading the static field).
- `CategoryManager.cs`: Replaced LINQ query syntax with method syntax; added `.Include(c => c.ProductSubcategories)` eager loading required because `ContentLayout.cshtml` iterates subcategories, and EF Core has lazy loading disabled by default.
- `ProductManager.cs`: Fixed `Common.DataEntities.Product` → `Common.DataEntities.Products` (correct DbSet name); fixed `Entities` parameter type → `CYCLE_STOREEntities`; added proper null-guarding on navigation properties; added `using Microsoft.EntityFrameworkCore` for EF Core query support.

### Controllers
- All controllers updated from `System.Web.Mvc` → `Microsoft.AspNetCore.Mvc`.
- `HomeController`: Added `SiteLayoutModel` with categories so the `ContentLayout` partial has data.
- `SiteLayoutController`: Removed `System.Web.UI.HtmlControls`, `System.Web.UI`, `System.Web.Http` imports.
- `ErrorController`: Cleaned up to ASP.NET Core style.

### App_Start (stubbed)
- `RouteConfig.cs`, `FilterConfig.cs`, `WebApiConfig.cs`: Replaced with empty namespaces; all functionality now in `Program.cs`.

### Views
- Created `Views/_ViewImports.cshtml`: Replaces `Views/Web.config` namespace declarations; adds Tag Helpers.
- Created `Views/_ViewStart.cshtml`: Sets default layout to `~/Views/Shared/_SiteLayout.cshtml`.
- `_SiteLayout.cshtml`: Replaced `Html.RenderAction("HeaderLayout", "SiteLayout")` with `@await Html.PartialAsync("~/Views/SiteLayout/HeaderLayout.cshtml", ...)` (ASP.NET Core equivalent; `RenderAction` was MVC5-only).
- `Views/Home/Default.cshtml`: Replaced `Html.RenderAction("ContentLayout", "SiteLayout")` with `@await Html.PartialAsync("~/Views/SiteLayout/ContentLayout.cshtml", Model)`.

### Helpers
- `Helpers/WebResource.cs`: Removed — the `UrlExtensions.WebResource()` helper depended on `System.Web.UI.Page` and `ClientScript.GetWebResourceUrl()`, neither of which exist in ASP.NET Core. Static resources are served directly from `wwwroot`.

### Static Files
- Created `wwwroot/` directory with `css/`, `Images/`, `favicon/`, and `js/` subdirectories.
- Copied `css/StyleSheet.css`, `Images/logo.png`, and all favicon assets into `wwwroot/`.
- Created placeholder JS files (`wwwroot/js/Default.js`, `wwwroot/js/HeaderLayout.js`) referenced by Razor views.
- Updated `_SiteLayout.cshtml` favicon/CSS `href` attributes to use tilde-rooted paths (`~/css/...`).

---

## Next Steps

1. **Connection string**: Update `appsettings.json` (`ConnectionStrings:CYCLE_STOREEntities`) with real SQL Server credentials before deployment. The current value preserves the original RDS hostname as a placeholder.

2. **EF Core schema verification**: The `OnModelCreating` maps entities to the `Production` schema based on the EDMX metadata. If the target database uses a different schema, update the `entity.ToTable("...", "schema")` calls accordingly.

3. **`FooterLayout` view**: `SiteLayoutController.FooterLayout()` action has no corresponding view file on disk (`Views/SiteLayout/FooterLayout.cshtml`). The action compiles but will return a 404 at runtime. Create the view if needed.

4. **Authentication/Authorization**: The original `Web.config` had Forms Authentication with a `SqlMembershipProvider`. These are entirely removed. If the application requires authentication, implement ASP.NET Core Identity or cookie authentication in `Program.cs`.

5. **ProductDescription table**: `GetProductDesc` in `ProductManager` queries `Production.ProductDescription`. This table must exist in the database (it is a standard AdventureWorks table). Verify the table is present before running.

6. **C1 (ComponentOne) references**: The original project referenced `C1.C1Report.4`, `C1.Web.Wijmo.Controls.4`, and `C1.Web.Wijmo.Controls.Design.4`. These are removed — they were GrapeCity/ComponentOne commercial controls with no net10.0 equivalents in the code that was present. If those features are needed, add the current Wijmo for .NET NuGet packages.

7. **Containerization**: Add a `Dockerfile` using the `mcr.microsoft.com/dotnet/aspnet:10.0` base image for Linux deployment (see KB doc 19).
