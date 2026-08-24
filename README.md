# VISCON-WMS 

## VISCON Warehouse Management System

A comprehensive ASP.NET WebForms-based Warehouse Management System designed to streamline inventory operations, supplier management, stock tracking, and product transfers across multiple warehouses.

---

## Features

- **Dashboard** - Visual overview of warehouse operations with key metrics
- **User Authentication** - Secure login system with password hashing
- **Product Management** - Add, view, and manage products
- **Stock Management** - Real-time stock tracking and monitoring
- **Supplier Management** - Manage supplier information and details
- **Warehouse Management** - Multi-warehouse support with location tracking
- **Supply Entry** - Record incoming supplies from suppliers
- **Transfer Management** - Transfer stock between warehouses
- **Withdrawal System** - Manage stock withdrawals and dispatch
- **Picklist Generation** - Generate picklists for order fulfillment
- **Reporting** - View detailed reports and analytics

---

## Tech Stack

- **Frontend**: ASP.NET WebForms, HTML, CSS, Bootstrap 5, jQuery
- **Backend**: C# (.NET Framework 4.7.2)
- **Database**: Microsoft SQL Server (LocalDB/SQL Express)
- **Authentication**: Custom password hashing with session management

---

## Screenshots

> Add your screenshots here in the `screenshots/` folder and update the links below

| Dashboard | Login | Stock Management |
|-----------|-------|-----------------|
| ![Dashboard](screenshots/dashboard.png) | ![Login](screenshots/login.png) | ![Stock](screenshots/stock.png) |

| Product Entry | Supplier | Warehouse |
|---------------|----------|-----------|
| ![Product](screenshots/product.png) | ![Supplier](screenshots/supplier.png) | ![Warehouse](screenshots/warehouse.png) |

---

## Prerequisites

Before running this project, ensure you have the following installed:

- [Visual Studio 2019/2022](https://visualstudio.microsoft.com/) (with ASP.NET workload)
- [.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or LocalDB
- [Git](https://git-scm.com/)

---

## Database Setup

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance (`DESKTOP\SQLEXPRESS1` or your local instance)
3. Create a new database named `InventoryMangaement`
4. Run the database script (provided separately) to create tables and seed data
5. Update the connection string in `Web.config` if your server name is different:

```xml
<connectionStrings>
    <add name="InventoryDb"
         connectionString="data source=YOUR_SERVER_NAME;initial catalog=InventoryMangaement;integrated security=true;TrustServerCertificate=True"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

---

## Installation

### Step 1: Clone the Repository
```bash
git clone https://github.com/mallick207021/VISCON-WMS-.git
cd VISCON-WMS-
```

### Step 2: Open in Visual Studio
1. Double-click on `My proj.sln` to open in Visual Studio
2. Restore NuGet packages (Build → Restore NuGet Packages)

### Step 3: Configure Database
1. Update the connection string in `Web.config` (see Database Setup above)
2. Ensure your SQL Server instance is running

### Step 4: Run the Application
1. Press `F5` or click the **Start** button in Visual Studio
2. The application will open in your default browser at `https://localhost:port`

---

## Default Login Credentials

> Update this section with actual credentials after database setup

| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Administrator |

---

## Project Structure

```
VISCON-WMS-
├── App_Data/              # Database files (if any)
├── App_Start/             # Application startup configs
│   ├── BundleConfig.cs    # JS/CSS bundling
│   └── RouteConfig.cs     # URL routing
├── Content/               # CSS, Bootstrap files
├── Images/                # Image assets
├── Scripts/               # JavaScript files
├── Properties/            # Assembly info
├── *.aspx                 # WebForms pages
├── *.aspx.cs              # Code-behind files
├── Web.config             # Application configuration
├── packages.config        # NuGet packages
└── My proj.sln            # Visual Studio solution
```

---

## Key Pages

| Page | Description |
|------|-------------|
| `Login.aspx` | User authentication |
| `Dashboard.aspx` | Main dashboard overview |
| `Dashboard2.aspx` | Extended dashboard with more metrics |
| `ProductEntry.aspx` | Add new products |
| `ProductDetails.aspx` | View product details |
| `Stock.aspx` | Stock overview |
| `Stockentry.aspx` | Add stock entries |
| `StockDetails.aspx` | View stock details |
| `Supplier.aspx` | Supplier management |
| `SupplierDetails.aspx` | View supplier details |
| `SupplyEntry.aspx` | Record supply shipments |
| `SupplyDetails.aspx` | View supply details |
| `Warehouse.aspx` | Warehouse management |
| `WarehouseEntry.aspx` | Add new warehouses |
| `WarehouseDetails.aspx` | View warehouse details |
| `TransferEntry.aspx` | Create transfer orders |
| `TransferDetails.aspx` | View transfer details |
| `Withdraw.aspx` | Manage withdrawals |
| `WithdrawEntry.aspx` | Create withdrawals |
| `WithdrawDetails.aspx` | View withdrawal details |
| `Picklist.aspx` | Generate picklists |
| `ReportView.aspx` | View reports |

---

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a new branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## License

This project is licensed under the MIT License.

---

## Contact

**Developer:** Mallick  
**GitHub:** [@mallick207021](https://github.com/mallick207021)  
**Email:** rajmaltinder306@gmail.com

---

## Acknowledgments

- Bootstrap 5 for responsive UI components
- jQuery for client-side interactions
- Microsoft ASP.NET WebForms framework

---

> Note: This is a demo/assignment project for educational purposes.
