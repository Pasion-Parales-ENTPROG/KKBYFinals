# KusinaHub
### Restaurant Ordering and Inventory Management System

## Project Overview

KusinaHub is a web-based restaurant ordering and inventory management system developed using ASP.NET Core MVC. It helps manage restaurant products, inventory, customer orders, payments, and stock monitoring in one system.

The system provides different access permissions for Admin, Cashier, and Kitchen Staff. It also includes a public Live Stock page where customers can view product availability.

## System Features and Functionalities

### 1. User Account Management
- Create and manage user accounts.
- Store user passwords using password hashing.
- Assign user roles such as Admin, Cashier, and Kitchen Staff.
- Restrict access to system modules based on user roles.

### 2. Product Management
- Add new restaurant products.
- View product information.
- Edit product details.
- Delete products.
- Manage product name, category, price, and serving size.

Product categories include:
- Silog
- Ala Carte
- Budbod

### 3. Inventory Management
- Manage the available stock of finished products.
- View product names and inventory quantities.
- Update stock quantities.
- Set minimum stock levels.
- Monitor the last updated date and time.

The inventory module focuses on finished products rather than raw materials.

### 4. Order Management
- Create customer orders.
- Add multiple products to one order.
- Specify the quantity of each product.
- Automatically calculate item subtotals and the total order amount.
- View order details.
- Update order status.

Order statuses:
- Pending
- Preparing
- Ready
- Completed

### 5. Order Item Management
Order items are created automatically when products are added to an order.

Each order item contains:
- Product
- Quantity
- Subtotal

This allows one order to contain multiple products.

### 6. Payment Management
- Select a payment method when creating an order.
- Set the payment status to Unpaid by default.
- Allow authorized staff to manually mark an order as Paid.
- Record the payment date when payment is confirmed.

Completing an order does not automatically mark its payment as Paid.

### 7. Dashboard
The dashboard provides an overview of restaurant operations, including:

- Pending orders
- Preparing orders
- Ready orders
- Low stock items
- Unpaid orders
- Total unpaid amount

This helps authorized staff monitor orders and inventory conditions.

### 8. Live Stock Monitoring
The Live Stock page allows customers and visitors to view available restaurant products.

It displays:
- Product name
- Price
- Remaining quantity
- Availability status

The page is view-only and does not require customers to log in.

### 9. Holiday Calendar
The Holiday Calendar retrieves public holiday information for the Philippines using the Nager.Date Public Holidays API.

Users can select a year and view the retrieved holiday dates and names.

API endpoint:

https://date.nager.at/api/v3/PublicHolidays/{year}/PH

## How the System Works

### Order and Inventory Workflow

1. The cashier logs in to the system.
2. The cashier creates a new customer order.
3. The cashier selects one or more products and enters their quantities.
4. The system checks the available inventory.
5. The system calculates the subtotal of each item and the total order amount.
6. The order is saved with the status Pending and payment status Unpaid.
7. Kitchen Staff prepares the order and updates its status.
8. When the order becomes Ready, it can be served to the customer.
9. When the order status changes to Completed, the system deducts the ordered quantities from inventory.
10. The cashier manually updates the payment status to Paid after receiving payment.

Inventory deduction is performed when an order is completed and is designed to happen only once for that order.

## User Roles and Access

Admin	
-Manages users, products, inventory, orders, and other system functions.

Cashier
-Creates and manages orders, views order information, and updates payment status.

Kitchen Staff
-Views orders, updates order status, and manages inventory.

Guest / Customer	
-Views the public Live Stock page without logging in.

Access to protected modules is controlled through authentication and role-based authorization.

## Security Features

KusinaHub implements basic security mechanisms, including:

- Cookie-based authentication
- Password hashing using ASP.NET Core PasswordHasher
- Role-based access control
- Authorization restrictions on protected controllers
- Anti-forgery token validation for applicable POST forms
- Entity Framework Core LINQ queries with automatic SQL parameterization

These features help protect user accounts, restrict access to authorized modules, and reduce the risk of common web application vulnerabilities.

Security testing and penetration testing are part of the system evaluation process.

## Technologies Used

- ASP.NET Core MVC
- C#
- .NET 10
- Entity Framework Core
- SQLite
- HTML
- CSS
- JavaScript
- Bootstrap
- Nager.Date Public Holidays API

## Database

The system uses SQLite as its database.

Main database entities include:
- User
- Product
- Inventory
- Order
- OrderItem

The Order and OrderItem entities support multiple products within a single customer order.

## Project Purpose

KusinaHub aims to simplify restaurant operations by integrating product management, inventory monitoring, order processing, and payment tracking into one web-based application.

It provides a centralized system that helps restaurant staff manage daily transactions and monitor the availability of finished products.

