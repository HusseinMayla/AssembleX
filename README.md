# AssembleX 🖥️⚡

**AssembleX** is a modern, full-stack web application and custom PC building platform. It combines a comprehensive hardware component catalog with an interactive rig builder, featuring automated compatibility checks, wattage estimation, and custom build management.

---

## 🌟 Key Features

- **Interactive PC Builder**: Select compatible parts (CPU, Motherboard, GPU, RAM, Storage, PSU, Case, Cooler) step-by-step with real-time feedback.
- **Automated Compatibility & Wattage Checks**: Validates socket compatibility (e.g., AM5, LGA1700), form factors, and computes total power consumption to recommend appropriate power supplies.
- **Hardware Catalog**: Filter and search PC components by brand, category, price, and detailed hardware specifications.
- **Build Management**: Save, edit, and organize multiple custom builds; generate shareable build links; and export specs to PDF, Excel, or CSV.
- **RESTful API & Swagger Support**: Complete `/api/v1/` endpoints for headless access and integrations, documented with Swagger UI.
- **Security & Roles**: Secure authentication and role-based authorization powered by ASP.NET Core Identity.

---

## 🛠️ Architecture & Tech Stack

AssembleX is engineered using a clean **N-Layer Architecture**:

- **Core Framework**: [.NET 8.0 LTS](https://dotnet.microsoft.com/) & C# 12
- **Presentation Layer (`AssembleX.Web`)**: ASP.NET Core MVC with Razor Views, RESTful Web APIs, Swagger / OpenAPI
- **Business Logic Layer (`AssembleX.Services`)**: Service Managers, Compatibility Verification Engine, AutoMapper
- **Data Access Layer (`AssembleX.Infrastructure`)**: Entity Framework Core 8, Repository & Unit of Work patterns, SQL Server
- **Domain Layer (`AssembleX.Core`)**: Plain domain entities, interfaces, DTOs, and enums with zero external dependencies
- **Unit Testing (`AssembleX.Tests`)**: xUnit, Moq, and FluentAssertions

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server/) (LocalDB, Express, or standard SQL Server)
- [Node.js](https://nodejs.org/) (optional, for scraper scripts if needed)

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/HusseinMayla/AssembleX.git
   cd AssembleX
   ```

2. **Configure Connection String**
   Update the database connection string in `AssembleX.Web/appsettings.json` (or `appsettings.Development.json`) to point to your local SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AssembleXDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Apply Migrations & Seed Data**
   ```bash
   dotnet ef database update --project AssembleX.Infrastructure --startup-project AssembleX.Web
   ```

4. **Run the Application**
   ```bash
   dotnet run --project AssembleX.Web
   ```

5. **Explore**
   - Web App: `https://localhost:5001` or `http://localhost:5000`
   - Swagger Documentation: `https://localhost:5001/swagger`

---

## 📁 Repository Structure

```
AssembleX/
├── AssembleX.Core/            # Domain entities, interfaces, and DTOs
├── AssembleX.Infrastructure/  # EF Core DbContext, migrations, and repositories
├── AssembleX.Services/        # Business logic, compatibility rules, and services
├── AssembleX.Web/             # MVC controllers, Razor views, Web APIs, and assets
├── AssembleX.Tests/           # Unit tests
└── scripts/                   # Scraper and data extraction utilities
```

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).