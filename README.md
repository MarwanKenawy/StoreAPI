# StoreAPI

A RESTful e-commerce Web API built with **ASP.NET Core 8**, **Entity Framework Core**, and **MySQL**. The project provides product and category management, user authentication, shopping cart operations, order processing, and role-based administration.

## Features

- **Authentication & Authorization**
  - User registration and login.
  - Password hashing.
  - JWT-based authentication.
  - Role-based authorization (`Admin` and `Customer`).
  - Protected user profile endpoints.

- **Product Management**
  - Create, read, update, and delete products.
  - Pagination, filtering, searching, and sorting.
  - Product-category relationships.
  - Protection against deleting products referenced by orders.

- **Category Management**
  - Create, read, update, and delete categories.
  - Prevent deletion of categories containing products.

- **Shopping Cart**
  - Add, update, and remove cart items.
  - Retrieve the authenticated user's cart.
  - Validate product availability and stock quantities.

- **Order Management**
  - Checkout and order creation.
  - Stock management during checkout.
  - Order history and order details.
  - Order status management.
  - Customer order cancellation with stock restoration.
  - Product information snapshots in order items.

- **User Management**
  - View and manage users (Admin only).
  - Update user roles.
  - Prevent demotion of the last administrator.

- **Error Handling**
  - Global exception-handling middleware.
  - Consistent API error responses.
  - Handling of database concurrency exceptions.

## Technologies

- C#
- ASP.NET Core 8 Web API
- Entity Framework Core 8
- MySQL
- Pomelo.EntityFrameworkCore.MySql
- JWT Authentication
- Swagger / OpenAPI
- xUnit
- SQLite (for automated testing)

## Architecture

The project follows a layered architecture:

- **Controllers:** Handle HTTP requests, responses, and authorization.
- **Services:** Contain application and business logic.
- **Repositories:** Handle database operations.
- **Unit of Work:** Coordinates database changes.
- **DTOs:** Define request and response data structures.
- **Models:** Represent database entities.
- **Middleware:** Handles global exceptions.

## Getting Started

### Prerequisites

- .NET 8 SDK
- MySQL Server
- An IDE such as Visual Studio or Visual Studio Code

### Configuration

Configure your database connection string and JWT settings in `appsettings.json` or through environment-specific configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StoreAPIDb;User=root;Password=YOUR_PASSWORD;"
  },
  "Jwt": {
    "Key": "YOUR_SECRET_KEY",
    "Issuer": "YOUR_ISSUER",
    "Audience": "YOUR_AUDIENCE",
    "ExpiresInMinutes": 60
  }
}
```

Use your actual configuration section names and values. Do not commit real database passwords or JWT signing keys to source control.

### Database Setup

Apply the existing Entity Framework Core migrations:

```bash
dotnet ef database update
```

### Run the API

```bash
dotnet restore
dotnet build
dotnet run
```

Open the Swagger UI using the URL displayed in the application output.

## Authentication

Register a user and log in to receive a JWT.

Include the token in the HTTP Authorization header when accessing protected endpoints:

```http
Authorization: Bearer YOUR_JWT_TOKEN
```

### Authorization Roles

| Operation | Customer | Admin |
|---|---|---|
| View products and categories | Yes | Yes |
| Manage products | No | Yes |
| Manage categories | No | Yes |
| Manage own cart | Yes | Yes |
| View own orders | Yes | Yes |
| Cancel own pending orders | Yes | Yes |
| Manage order statuses | No | Yes |
| Manage users and roles | No | Yes |

## API Endpoints

### Users

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Users/register` | Register |
| POST | `/api/Users/login` | Login |
| GET | `/api/Users/me` | Get current user |
| GET | `/api/Users` | Get all users (Admin) |
| GET | `/api/Users/{id}` | Get user (Admin) |
| PUT | `/api/Users/{id}/role` | Update user role (Admin) |

### Products

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Get products |
| GET | `/api/Products/{id}` | Get product |
| POST | `/api/Products` | Create product (Admin) |
| PUT | `/api/Products/{id}` | Update product (Admin) |
| DELETE | `/api/Products/{id}` | Delete product (Admin) |

### Categories

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Get categories |
| GET | `/api/Categories/{id}` | Get category |
| POST | `/api/Categories` | Create category (Admin) |
| PUT | `/api/Categories/{id}` | Update category (Admin) |
| DELETE | `/api/Categories/{id}` | Delete category (Admin) |

### Cart

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Cart/me` | Get current user's cart |
| POST | `/api/Cart/items` | Add item |
| PUT | `/api/Cart/items/{productId}` | Update item quantity |
| DELETE | `/api/Cart/items/{productId}` | Remove item |

### Orders

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Order/checkout` | Checkout |
| GET | `/api/Order` | Get current user's orders |
| GET | `/api/Order/{id}` | Get order details |
| PUT | `/api/Order/{id}/status` | Update order status (Admin) |
| GET | `/api/Order/all` | Get all orders (Admin) |
| PUT | `/api/Order/{id}/cancel` | Cancel own pending order |

## Testing

The project includes automated unit and integration tests using:

- **xUnit** for test execution and assertions.
- **SQLite in-memory** for isolated database testing.
- **Microsoft.AspNetCore.Mvc.Testing** for API integration tests.

Run the complete test suite:

```bash
dotnet test
```

## Future Improvements

- Deployment to a cloud hosting platform.
- Production-ready secrets and environment configuration.
- Additional monitoring and logging.
- Further concurrency protection for order operations.
