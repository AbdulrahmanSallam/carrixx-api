# 🚗 Carrixx - Vehicle Dealership Management System

A modern, full-stack vehicle dealership management system built with **.NET 10** and **Clean Architecture**. Manage vehicle inventory, process sales, handle customer inquiries, and view analytics through a comprehensive admin dashboard.

---

## ✨ Features

- 🔐 **JWT Authentication** with refresh tokens & role-based authorization
- 🏎️ **Vehicle Management** - CRUD, search, filtering, images, status workflow
- 🏷️ **Catalog Management** - Brands, Models, Features with categories
- 💰 **Sales Processing** - Automatic status updates, revenue reports
- 📨 **Customer Inquiries** - Public submission with admin response system
- 📊 **Admin Dashboard** - Real-time statistics and analytics
- 🛡️ **Global Exception Handling** - No try-catch in controllers
- 🧪 **65+ Test Cases** - Unit & integration tests across all layers

---

## 🏗️ Architecture

| Layer              | Description                                         |
| ------------------ | --------------------------------------------------- |
| **API**            | Controllers, Middleware, Mapping                    |
| **Application**    | CQRS (Commands/Queries), Interfaces, Behaviors      |
| **Domain**         | Entities, Value Objects, Smart Enums, Domain Events |
| **Infrastructure** | EF Core, Repositories, Identity, JWT                |
| **Contracts**      | DTOs, Request/Response Models                       |

**Design Patterns:** CQRS with MediatR, Repository Pattern, Unit of Work, Domain Events, Value Objects, Smart Enums

---

## 🛠️ Tech Stack

| Category       | Technology                         |
| -------------- | ---------------------------------- |
| Framework      | .NET 10 Web API                    |
| Language       | C# 12                              |
| Database       | SQL Server (LocalDB)               |
| ORM            | Entity Framework Core 10           |
| Auth           | JWT Bearer + ASP.NET Core Identity |
| CQRS           | MediatR 14                         |
| Validation     | FluentValidation                   |
| Error Handling | ErrorOr Pattern                    |
| Enums          | Ardalis SmartEnum                  |
| Testing        | xUnit, Moq, FluentAssertions       |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB (or any SQL Server)

### Installation

```bash
# Clone the repository
git clone https://github.com/abdulrahmn/Carrixx.git
cd Carrixx

# Set JWT secret
dotnet user-secrets init --project src/Carrixx.Api
dotnet user-secrets set "JwtSettings:Secret" "your-super-secret-key-minimum-32-characters-long" --project src/Carrixx.Api

# Run migrations
dotnet ef database update --project src/Carrixx.Infrastructure --startup-project src/Carrixx.Api

# Run the application
dotnet run --launch-profile https --project src/Carrixx.Api
```

API available at: `https://localhost:7079` | `http://localhost:5261`

### Default Admin

| Email                | Password     |
| -------------------- | ------------ |
| abdulrahmn@gmail.com | Admin@123456 |

---

## 📁 Project Structure

```
Carrixx/
├── src/
│   ├── Carrixx.Api/                    # Web API
│   ├── Carrixx.Application/            # CQRS Handlers & Interfaces
│   ├── Carrixx.Domain/                 # Entities & Business Rules
│   ├── Carrixx.Infrastructure/         # Data Access & External Services
│   └── Carrixx.Contracts/              # DTOs & API Contracts
└── tests/
    ├── Carrixx.Domain.Tests/           # Domain Unit Tests
    ├── Carrixx.Application.Tests/      # Handler Tests
    └── Carrixx.Api.Tests/              # Integration Tests
```

---

## 🔌 API Endpoints

### Auth

| Method | Endpoint              | Auth |
| ------ | --------------------- | ---- |
| POST   | /auth/login           | No   |
| POST   | /auth/register        | No   |
| POST   | /auth/refresh-token   | No   |
| GET    | /auth/profile         | Yes  |
| POST   | /auth/change-password | Yes  |

### Brands

| Method | Endpoint                   | Roles                    |
| ------ | -------------------------- | ------------------------ |
| GET    | /brands                    | Public                   |
| GET    | /brands/{id}               | Public                   |
| POST   | /brands                    | Admin, Inventory Manager |
| PUT    | /brands/{id}               | Admin, Inventory Manager |
| PATCH  | /brands/{id}/toggle-status | Admin                    |

### Models

| Method | Endpoint                | Roles                    |
| ------ | ----------------------- | ------------------------ |
| GET    | /models/brand/{brandId} | Public                   |
| POST   | /models                 | Admin, Inventory Manager |

### Features

| Method | Endpoint       | Roles                    |
| ------ | -------------- | ------------------------ |
| GET    | /features      | Public                   |
| POST   | /features      | Admin, Inventory Manager |
| PUT    | /features/{id} | Admin, Inventory Manager |

### Vehicles

| Method | Endpoint                                       | Roles                                   |
| ------ | ---------------------------------------------- | --------------------------------------- |
| GET    | /vehicles                                      | Public                                  |
| GET    | /vehicles/{id}                                 | Public                                  |
| GET    | /vehicles/search                               | Public                                  |
| POST   | /vehicles                                      | Admin, Inventory Manager                |
| PUT    | /vehicles/{id}                                 | Admin, Inventory Manager                |
| DELETE | /vehicles/{id}                                 | Admin                                   |
| PATCH  | /vehicles/{id}/status                          | Admin, Inventory Manager, Sales Manager |
| PATCH  | /vehicles/{id}/featured                        | Admin, Sales Manager                    |
| POST   | /vehicles/{id}/images                          | Admin, Inventory Manager                |
| PATCH  | /vehicles/{vehicleId}/images/{imageId}/primary | Admin, Inventory Manager                |

### Sales

| Method | Endpoint      | Roles                              |
| ------ | ------------- | ---------------------------------- |
| POST   | /sales        | Admin, Sales Manager, Sales Person |
| GET    | /sales        | Admin, Sales Manager               |
| GET    | /sales/report | Admin, Sales Manager               |

### Inquiries

| Method | Endpoint                | Roles                              |
| ------ | ----------------------- | ---------------------------------- |
| POST   | /inquiries              | Public                             |
| GET    | /inquiries              | Admin, Sales Manager, Sales Person |
| POST   | /inquiries/{id}/respond | Admin, Sales Manager, Sales Person |

### Admin

| Method | Endpoint         | Roles                |
| ------ | ---------------- | -------------------- |
| GET    | /admin/dashboard | Admin, Sales Manager |

---

## 👥 Roles

| Role                  | Permissions                                 |
| --------------------- | ------------------------------------------- |
| **Admin**             | Full access                                 |
| **Sales Manager**     | Sales, inquiries, dashboard, vehicle status |
| **Sales Person**      | Create sales, respond to inquiries          |
| **Inventory Manager** | Manage vehicles, brands, models, features   |
| **Customer**          | View vehicles, submit inquiries             |

---

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run specific layer
dotnet test tests/Carrixx.Domain.Tests
dotnet test tests/Carrixx.Application.Tests
dotnet test tests/Carrixx.Api.Tests
```

**Coverage:** 65+ test cases across Domain, Application, and API layers

---

## 📄 License

MIT License

---

## 👤 Author

**Abdulrahman Sallam**

- GitHub: [@AbdulrahmanSallam](https://github.com/AbdulrahmanSallam)
