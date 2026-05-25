# Retail Ordering Website

A complete hackathon-ready Full Stack .NET project for ordering Pizza, Cold Drinks, and Breads.

## Tech Stack
- **Backend:** ASP.NET Core Web API (.NET 10/8), Entity Framework Core, SQL Server, JWT Auth.
- **Frontend:** Angular 17/18, Angular Material, RxJS, Reactive Forms.

## Folder Structure
```
RetailOrderingSystem/
├── Backend/                 # .NET Web API Solution
├── Frontend/                # Angular Application
├── Database/                # SQL Scripts
└── README.md
```

## Features
- **Customer:** Browse menu, add to cart, checkout, view order history.
- **Admin:** Dashboard with revenue/order metrics, manage overall system.
- **Staff:** View incoming orders and update order statuses.
- **Security:** JWT role-based authentication and route guards.

## Prerequisites
- [.NET 8 or newer SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/)
- SQL Server (LocalDB default connection string)

## Setup & Run Instructions

### 1. Database Setup
The Entity Framework migrations have already been applied if you ran the setup, or you can run:
```bash
cd Backend
dotnet ef database update -p RetailOrder.Infrastructure -s RetailOrder.Api
```
Alternatively, execute the SQL script in `Database/schema.sql` on your SQL Server instance.

### 2. Run Backend
```bash
cd Backend/RetailOrder.Api
dotnet run
```
The API will run on `http://localhost:5271` (or the port specified in your console). Swagger API documentation is available at `http://localhost:5271/swagger`.

### 3. Run Frontend
Open a new terminal:
```bash
cd Frontend/retail-order-app
npm install
npm start
```
The Angular app will run on `http://localhost:4200`.

### 4. Test Accounts
Since the system relies on JWT auth, you can register new users through the UI and select their roles (Customer, Admin, Staff).

Enjoy ordering! 🍕
