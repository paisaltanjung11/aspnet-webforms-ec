<div align="center">
  <h1>🃏 E-Commerce Shop</h1>
  <p><b>E-Commerce Card Shop Application</b></p>
  
  ![.NET](https://img.shields.io/badge/.NET-4.7.2-512BD4?logo=dotnet&logoColor=white)
  ![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
  ![Entity Framework](https://img.shields.io/badge/Entity%20Framework-6.2.0-512BD4?logo=dotnet&logoColor=white)
  ![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoft-sql-server&logoColor=white)
  ![ASP.NET](https://img.shields.io/badge/ASP.NET%20Web%20Forms-4.7.2-512BD4?logo=dotnet&logoColor=white)
  
  *A complete e-commerce platform for card sales with shopping cart, transaction management, and reporting features*
</div>

---

## 📋 Project Description

**LOrdCardShop** is a web-based e-commerce application for card sales (card shop) built using ASP.NET Web Forms. This application provides a complete platform for card product management, shopping cart system, and transaction processing with integrated reporting features.

## 🎯 Key Features

### User Management

- **Registration & Login**: User authentication system with validation
- **User Profile**: User profile data management (name, email, gender, date of birth)
- **Role-based Access Control**: Access separation between Admin and Customer

### Product Management (Card)

- **CRUD Operations**: Create, Read, Update, Delete for card products
- **Product Search**: Card search feature by name
- **Product Details**: Complete card information (name, price, description, type, foil status)
- **Card Categories**: Support for Monster and Spell card types
- **Input Validation**: Data validation to ensure product information quality

### E-Commerce System

- **Shopping Cart**: Shopping cart to manage items before checkout
- **Checkout Process**: Payment and transaction confirmation process
- **Transaction Management**:
  - Transaction management for admin
  - Transaction history for customers
  - Complete transaction details
- **Transaction Reports**: Transaction reports using Crystal Reports

## 🛠️ Technologies Used

### Backend Framework

- **ASP.NET Web Forms** (.NET Framework 4.7.2)
- **C#** as the primary programming language
- **Entity Framework 6.2.0** for Object-Relational Mapping (ORM)

### Database

- **Microsoft SQL Server LocalDB** as the database server
- **Entity Framework Code First** approach with Database-First modeling

### Reporting

- **SAP Crystal Reports 13** for transaction report generation

### Development Tools

- **Microsoft Visual Studio** (recommended IDE)
- **NuGet Package Manager** for dependency management

## 📁 Project Structure

```
ProjectPSD/
├── Controller/          # Business logic layer - validation and application flow control
│   ├── CardController.cs
│   ├── CartController.cs
│   ├── TransactionDetailController.cs
│   ├── TransactionHeaderController.cs
│   └── UsersController.cs
│
├── Handler/             # Intermediate layer between Controller and Repository
│   ├── CardHandler.cs
│   ├── CartHandler.cs
│   ├── TransactionDetailHandler.cs
│   ├── TransactionHeaderHandler.cs
│   └── UsersHandler.cs
│
├── Repository/          # Data access layer - database interaction
│   ├── CardRepository.cs
│   ├── CartRepository.cs
│   ├── TransactionDetailRepository.cs
│   ├── TransactionHeaderRepository.cs
│   └── UserRepository.cs
│
├── Factory/            # Factory pattern for object creation
│   ├── CardFactory.cs
│   ├── CartsFactory.cs
│   ├── TransactionDetailFactory.cs
│   ├── TransactionHeaderFactory.cs
│   └── UsersFactory.cs
│
├── Model/              # Entity models and database context
│   ├── Card.cs
│   ├── Cart.cs
│   ├── TransactionDetail.cs
│   ├── TransactionHeader.cs
│   ├── User.cs
│   └── LOrdCardShopModel.edmx
│
├── View/               # ASP.NET Web Forms pages
│   ├── Home.aspx
│   ├── Login.aspx
│   ├── Register.aspx
│   ├── Profile.aspx
│   ├── ManageCard.aspx
│   ├── AddCard.aspx
│   ├── EditCard.aspx
│   ├── CardDetail.aspx
│   ├── OrderCard.aspx
│   ├── Cart.aspx
│   ├── CheckOut.aspx
│   ├── TransactionHistory.aspx
│   ├── TransactionDetail.aspx
│   ├── HandleTransaction.aspx
│   ├── TransactionReport.aspx
│   └── Navbar.Master
│
├── CrystalReport/      # Crystal Reports templates
│   └── CrystalReport1.rpt
│
├── App_Data/           # Database files
│   └── LOrdCardShop.mdf
│
└── Web.config          # Application configuration
```

## 🏗️ Application Architecture

This application uses **Layered Architecture Pattern** with clear separation of concerns:

1. **Presentation Layer (View)**: ASP.NET Web Forms for UI
2. **Controller Layer**: Business logic validation and flow control
3. **Handler Layer**: Bridge between Controller and Repository
4. **Repository Layer**: Data access operations
5. **Factory Layer**: Object creation pattern
6. **Model Layer**: Entity models and database context

### Data Flow

```
View → Controller → Handler → Repository → Factory → Model → Database
```

## 📦 Installation Prerequisites

### Software Requirements

- **Windows OS** (Windows 10/11 or Windows Server)
- **Visual Studio 2017 or newer** with components:
  - ASP.NET and web development workload
  - .NET Framework 4.7.2 SDK
- **SQL Server LocalDB** (usually installed with Visual Studio)
- **SAP Crystal Reports for Visual Studio** (for reporting features)

### NuGet Packages

This project uses the following packages (automatically installed via `packages.config`):

- EntityFramework (v6.2.0)
- Microsoft.CodeDom.Providers.DotNetCompilerPlatform (v2.0.1)

## 🚀 How to Run the Project

1. **Clone or download** this repository
2. **Open solution file** `ProjectPSD.sln` with Visual Studio
3. **Restore NuGet packages**:
   - Right-click on solution → Restore NuGet Packages
   - Or run: `Update-Package -reinstall` in Package Manager Console
4. **Setup Database**:
   - LocalDB database is already available in `App_Data/LOrdCardShop.mdf` folder
   - Ensure SQL Server LocalDB is installed
5. **Build Solution**:
   - Press `Ctrl + Shift + B` or select Build → Build Solution
6. **Run Application**:
   - Press `F5` or select Debug → Start Debugging
   - Application will run in default browser (usually `http://localhost:port`)

## 🔧 Database Configuration

Connection string can be configured in `Web.config` file:

```xml
<connectionStrings>
  <add name="LOrdCardShopEntities"
       connectionString="data source=(LocalDB)\MSSQLLocalDB;
                        attachdbfilename=|DataDirectory|\LOrdCardShop.mdf;
                        integrated security=True;
                        MultipleActiveResultSets=True;
                        App=EntityFramework"
       providerName="System.Data.EntityClient"/>
</connectionStrings>
```

## 👥 User Roles

### Customer

- View card catalog
- Add items to cart
- Perform checkout
- View transaction history
- Manage profile

### Admin

- All Customer features
- Product management (CRUD cards)
- Transaction management
- Generate transaction reports

## 📊 Data Models

### User

- UserID, UserName, UserEmail, UserPassword
- UserGender, UserDOB, UserRole

### Card

- CardID, CardName, CardPrice, CardDesc
- CardType (Monster/Spell), isFoil

### Cart

- CartID, UserID, CardID, Quantity

### TransactionHeader

- TransactionID, UserID, TransactionDate, Status

### TransactionDetail

- TransactionID, CardID, Quantity, Price

## 🔒 Validation & Business Rules

### Card Validation

- Card name: 5-30 characters, letters and spaces only
- Price: minimum Rp 10,000
- Description: cannot be empty

### User Validation

- Email must be unique and valid
- Password must meet security criteria
- Date of birth must be valid

## 📝 Reporting Features

The application uses **Crystal Reports** to generate transaction reports with features:

- Export to various formats (PDF, Excel, etc.)
- Data filtering and sorting
- Professional formatting

## 🤝 Contributing

This project is the result of learning and developing an e-commerce application using Microsoft stack technologies. For contributions or questions, please create an issue or pull request.

## 📄 License

This project is created for learning purposes and portfolio development.

## 👨‍💻 Developer

Developed as part of Project PSD (Database System Development).

---

**Note**: Ensure all dependencies are installed correctly before running the application. If you encounter issues with Crystal Reports, make sure SAP Crystal Reports runtime is installed on the system.


