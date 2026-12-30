# VisionOptica

**Optical Store Management Application**

VisionOptica is a desktop application designed to support the day-to-day operations of an optical store. It brings together customer records, eye-care professional information, product catalogs, and service orders in one application.

The project is built with **.NET MAUI 10**, follows the **Model-View-ViewModel (MVVM)** architectural pattern, and uses **SQLite** for local data persistence.

> **Current platform:** Windows  
> **Project status:** In development

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Database](#database)
- [Development Workflow](#development-workflow)
- [Getting Started](#getting-started)
- [Running the Application](#running-the-application)
- [Current Limitations](#current-limitations)
- [License](#license)
- [Author](#author)

---

## Overview

VisionOptica aims to simplify the management of information and routine operations in an optical store.

The application provides dedicated areas for maintaining customer and doctor records, organizing frames and lenses, managing their manufacturers, and creating service orders containing prescription and payment information.

The application currently targets **Windows**.

## Features

### Authentication and Users
- Login screen.
- User record management.
- Reset User password
- JWT Token for Authentication and Expiration Token

### Customer Management
- Create, view, search, update, and delete customer records.
- Store customer names and telephone numbers.

### Doctor Management
- Create, view, search, update, and delete doctor records.
- Store professional and address information.

### Frame Management
- Maintain frame records.
- Store frame codes, names, prices, manufacturer information, and product attributes.
- Manage frame manufacturers.

### Lens Management
- Maintain lens records.
- Store prices, estimated delivery times, manufacturer information, and product attributes.
- Manage lens manufacturers.

### Service Orders
- Create service orders associated with customer and doctor records.
- Select frames and lenses from the registered catalog.
- Record prescription measurements for the left and right eyes, for near and distance vision.
- Record payment method, payment amount, and order total.
- Display an order summary.

*Feature availability may change as development continues. See [Current Limitations](#current-limitations) for operations that are not yet implemented.*

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application logic |
| .NET MAUI 10 | Cross-platform application framework |
| XAML | User interface definition |
| CommunityToolkit.Maui | .NET MAUI extensions |
| MVVM Community Toolkit | MVVM helpers and source generators |
| Microsoft.Extensions.DependencyInjection | Dependency injection and service registration |
| SQLite | Local relational data storage |
| sqlite-net-pcl | SQLite data access |
<<<<<<< HEAD
| PDFsharp | Create PDF documents |
=======
| MVVM Community Toolkit | MVVM helpers and source generators |
| CommunityToolkit.Maui | .NET MAUI extensions |
| Microsoft.Extensions.DependencyInjection | Dependency injection and service registration |
| Isopoh.Cryptography.Argon2 | Encrypt User Password |
| System.IdentityModel.Tokens.Jwt | Generate Token for authenticated User |

### Main NuGet Packages

- `CommunityToolkit.Maui` – 10.0.0
- `CommunityToolkit.Mvvm` – 8.4.2
- `Microsoft.Maui.Controls` – 10.0.0
<<<<<<< HEAD
- `sqlite-net-pcl` – 1.9.172
- `Microsoft.Maui.Controls` – 10.0.0
- `Isopoh.Cryptography` – 2.0.0
- `System.IdentityModel.Tokens.Jwt` – 8.25.0
- `PDFsharp` – 6.2.4
=======
>>>>>>> f593794877e8265e837305630efc7b6b60cf3971
- `Isopoh.Cryptography` – 2.0.0
- `System.IdentityModel.Tokens.Jwt` – 8.25.0

Package versions are based on the project file and may be updated as the project evolves.

## Architecture

VisionOptica follows the **Model-View-ViewModel (MVVM)** pattern to separate the user interface from presentation logic and data operations.

The solution is organized into the following main layers:

| Layer | Responsibility |
|---|---|
| `Model` | Application entities and enumerations |
| `Views` | XAML screens and their code-behind files |
| `ViewModel` | Presentation logic, commands, and data binding |
| `Services` | Data access and application operations |
| `Security` | Encription and Token operations |
| `Converters` | Value converters used by the user interface |
| `Selectors` | Selectors to generate dynamic views accordingly to data |

Services are registered through .NET MAUI dependency injection in `MauiProgram.cs`. Interfaces are used by service implementations and ViewModels to keep responsibilities separated.

### Simplified MVVM Flow

```text
+----------------------+
|        Views         |
|      (XAML UI)       |
+----------+-----------+
           |
           | Data Binding / Commands
           v
+----------------------+
|      ViewModels      | 
| Presentation Logic   | 
+----------+-----------+
           |
           | Service Interfaces
           v
+----------------------+
|       Services       |
| Data Operations      |
+----------+-----------+
           |  
           v 
+----------------------+
|       SQLite         |
|    Local Database    |
+----------------------+
```

## Project Structure

The main source-code structure is organized as follows:

```text
VisionOptica/
├── Converters/
├── Selectors/
├── Data/
├── Model/
│   └── Enums/
├── PdfGenerater/
├── Platforms/
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
├── Resources/
│   └── Styles/
├── Security/
├── Services/
│   ├── ClientServices/
│   ├── DoctorServices/
│   ├── FrameServices/
│   ├── LensServices/
│   ├── LoginServices/
│   ├── ServiceOrderServices/
│   └── UserServices/
├── ViewModel/
│   ├── ClientViewModels/
│   ├── DoctorViewModel/
│   ├── FrameManufacturerViewModels/
│   ├── FrameViewModels/
│   ├── LoginViewModel/
│   ├── LensManufacturerViewModels/
│   ├── LensViewModels/
│   └── ServiceOrderViewModels/
├── Views/
│   ├── LoginViews/
│   ├── LensViews/
│   ├── ClientViews/
│   ├── DoctorViews/
│   ├── FrameManufacturerViews/
│   ├── FrameViews/
│   ├── LensManufacturerViews/
│   ├── LensViews/
│   ├── ServiceOrderViews/
│   └── UserViews/
├── App.xaml
├── AppShell.xaml
├── MauiProgram.cs
└── VisionOptica.csproj
```

## Database

VisionOptica uses **SQLite** as its local database.

The database file is named:

```text
VisionOpticaDB.db3
```

It is stored in the application's local application-data directory using `Environment.SpecialFolder.LocalApplicationData`.

Database tables are initialized by the application's services when needed.

## Development Workflow

The repository uses two main branches to separate ongoing development from the stable application version.

| Branch | Purpose |
|---|---|
| `dev` | Main development branch. New features, changes, and improvements are implemented here. |
| `main` | Stable branch containing changes that have been tested and merged from `dev`. |

### Workflow

1. New features and code changes are developed in `dev`.
2. Changes are tested and validated.
3. Once testing is successful, `dev` is merged into `main`.
4. `main` therefore represents the stable version of the project.

```text
dev
 |
 |  Develop new features
 |  Implement improvements
 |  Test and validate
 |
 v
Successful testing
 |
 |  Merge
 v
main
 |
 v
Stable version
```

## Getting Started

### Prerequisites

To build and run VisionOptica on Windows, you need:

- Windows 10 or Windows 11.
- Visual Studio with the **.NET MAUI development workload**, or a compatible .NET 10 SDK and MAUI workload.
- The Windows App SDK components required by your .NET MAUI development environment.

### Clone the Repository

```bash
git clone https://github.com/eltonpds/VisionOptica.git
```

Navigate to the project directory:

```bash
cd VisionOptica
```

### Open the Solution

Open `VisionOptica.slnx` in Visual Studio.

Select the Windows target and build the application.

## Running the Application

1. Make sure the .NET MAUI workload is installed.
2. Open `VisionOptica.slnx` in Visual Studio.
3. Select the Windows Machine run target.
4. Build and run the application.

The application initializes and accesses its SQLite database in the local application-data directory.

## Current Limitations

- Windows is the only platform currently considered supported by the project.
- Other platform folders and target frameworks are present in the project, but they are not currently presented as supported release targets.
- Some service-order operations, including update and delete, are not yet implemented.
- The application is still under development; functionality and structure may change.

## License

MIT License

## Author

**Elton Santos**

GitHub: [@eltonpds](https://github.com/eltonpds)

---

*VisionOptica — simplifying optical store management through technology.*
