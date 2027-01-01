# Grocery Store Management System

A desktop-based **Grocery Store Management System** developed using **C# Windows Forms**, **.NET Framework 4.7.2**, and **Microsoft SQL Server**. The application supports day-to-day grocery store operations through two user roles: **Admin** and **Salesman**.

The system brings product and inventory maintenance, staff account administration, in-store sales processing, a simulated payment step, invoice generation, and sales record viewing into one Windows desktop application.

> **Project context:** This is an academic software project. The payment window is a demonstration interface only; it does not connect to any real payment provider or move real money.

## Table of Contents

- [Project Overview](#project-overview)
- [Project Objectives](#project-objectives)
- [Main Features](#main-features)
- [Demo Payment System](#demo-payment-system)
- [Application Screenshots](#application-screenshots)
- [System Workflow](#system-workflow)
- [System Architecture](#system-architecture)
- [Database Design](#database-design)
- [Technology Stack](#technology-stack)
- [Setup and Execution](#setup-and-execution)
- [User Roles and Account Registration](#user-roles-and-account-registration)
- [Project Structure](#project-structure)
- [Known Limitations](#known-limitations)

## Project Overview

The Grocery Store Management System is designed to support the main operational activities of a grocery store. An Admin can maintain product information and stock, manage staff accounts, and review recorded sales. A Salesman can search available products, add items to a cart, calculate the bill, proceed through the demo payment window, and display the generated receipt.

The application uses a SQL Server database to store product, user, invoice, and invoice-detail records. The Windows Forms interface provides separate working areas according to the signed-in user's role.

## Project Objectives

The main objectives of the project are to:

1. Provide a centralized interface for maintaining grocery product and inventory records.
2. Support separate Admin and Salesman access according to account role and status.
3. Allow Salesmen to search products, prepare a cart, and process in-store purchases.
4. Calculate transaction totals, including the application's displayed 5% VAT.
5. Provide a simulated payment step before completing checkout.
6. Generate invoice records and corresponding invoice-detail records for completed sales.
7. Allow Admin users to maintain staff accounts and review sales records.
8. Store application data in a relational SQL Server database.

## Main Features

### Admin

- **Inventory management:** Add, view, update, search, and remove product records.
- **Product information:** Maintain product ID, product name, category, unit price, stock quantity, expiry date, and supplier.
- **Staff management:** Create and maintain Admin and Salesman accounts.
- **Account status management:** Review account status and activate or deactivate accounts; pending Salesman registrations can be reviewed by an Admin.
- **Sales reporting:** View recorded invoice numbers, Salesman names, subtotals, grand totals, payment methods, and transaction date/time.
- **Password reset:** Access the password-reset interface.

### Salesman

- Sign in using an active Salesman account.
- Search products by product ID or product name.
- Select a product and specify its quantity.
- Add products to the shopping cart.
- Review cart items and calculated prices.
- View subtotal, 5% VAT, discount display, and grand total.
- Open the demo payment window during checkout.
- Select Cash, Mobile Banking, or Bank as the demo payment method.
- Confirm the demo payment and display the generated receipt.
- Access the password-reset interface.

### Account Registration

- Sign Up is available for Salesman accounts.
- A newly registered Salesman account is assigned the `Pending` status.
- Pending accounts cannot sign in until an Admin approves them by changing the account status to `Active`.
- Inactive accounts cannot sign in.
- Admin users can also create Admin or Salesman accounts from the Staff Details section.

## Demo Payment System

The project includes a separate **Payment** Windows Form (`Payment.cs`) that is displayed as part of the checkout process. It is a local simulation for demonstrating the payment workflow.

### Available Demo Payment Methods

| Payment method | Demo behaviour |
|---|---|
| Cash | The Salesman enters the amount received. The form checks that it is not less than the amount due and displays the change to return. |
| Mobile Banking | The Salesman selects a provider from bKash, Nagad, or Rocket. The application generates a demonstration transaction ID. |
| Bank | The Salesman selects a bank from BRAC Bank, City Bank, Islami Bank, or Sonali Bank. The application generates a demonstration transaction ID. |

### Payment Workflow

1. The Salesman reviews the cart and proceeds to checkout.
2. The Payment window displays the amount to pay.
3. The Salesman selects a payment method.
4. For Cash, the Salesman enters the cash received and the application calculates the change.
5. For Mobile Banking or Bank, the Salesman selects a provider/bank and the form displays a generated `DEMO-` transaction ID.
6. Selecting **Confirm Payment** returns a successful demo result to the checkout process.
7. The completed sale is recorded and the receipt is displayed.
8. Selecting **Cancel** closes the payment window without confirming the payment, leaving the cart available.

> **Important:** This is not a real payment gateway integration. No request is sent to bKash, Nagad, Rocket, or any bank. No real transaction takes place, and the generated `DEMO-` transaction ID is only a sample identifier. The interface does not ask for a PIN, OTP, card number, or banking password.

## Application Screenshots

The following screenshots illustrate the main application screens and representative workflows. The public staff-management screenshot has sensitive password values obscured.

### Sign In

The Sign In screen accepts a User ID and password. It also provides access to the Salesman registration flow.

![Grocery Store Management System sign-in screen](screenshots/sign-in.jpg)

### Admin Panel — Inventory Management

The inventory screen displays product details such as product ID, product name, category, price in BDT, stock quantity, expiry date, and supplier. It provides controls for maintaining product records and searching the inventory.

![Admin inventory with product records](screenshots/admin-inventory.jpg)

The product-entry area can also be used to enter a new product's details before saving the record.

![Admin inventory product-entry example](screenshots/admin-inventory-entry.jpg)

### Admin Panel — Staff Details

The Staff Details section displays staff account information and provides controls for saving, removing, clearing, and changing account status. The screenshot is redacted to avoid publishing visible password values.

![Admin staff details with sensitive values obscured](screenshots/admin-staff-details-redacted.jpg)

### Admin Panel — Sales Report

The Sales Report section presents recorded invoice information, including invoice number, Salesman name, subtotal, grand total, payment method, and date/time. The search field supports finding records by Salesman name or invoice number.

![Admin sales report](screenshots/admin-sales-report.jpg)

The following updated screenshot shows the Sales Report with recorded sales after the demo payment workflow was added.

![Updated Admin sales report showing payment records](screenshots/admin-sales-report-payment-update.jpg)

### Salesman Dashboard — Product Selection and Cart

The Salesman dashboard provides a product list, product search, quantity entry, and cart. The following screenshot shows a cart containing selected grocery items and the calculated bill.

![Salesman dashboard with items in cart](screenshots/salesman-cart-filled.jpg)

The dashboard also supports the initial state before items are added to the cart.

![Salesman dashboard with an empty cart](screenshots/salesman-cart-empty.jpg)

### Demo Payment Window

The Payment window displays the amount due and allows the Salesman to choose Cash, Mobile Banking, or Bank. In the example below, Cash is selected and the form calculates the change from the amount received.

![Demo payment window with cash payment selected](screenshots/demo-payment-window.jpg)

### Generated Cash Receipt

After the demo payment is confirmed, the application displays a receipt containing the invoice number, Salesman, transaction date, purchased products, quantities, prices, subtotal, VAT, discount display, and grand total.

![Generated grocery store cash receipt](screenshots/cash-receipt.jpg)

The updated receipt screenshot below shows an example receipt produced through the revised checkout/payment workflow.

![Updated cash receipt](screenshots/cash-receipt-payment-update.jpg)

## System Workflow

The application workflow can be summarized as follows:

1. A user opens the application and reaches the Sign In screen.
2. An existing active Admin or Salesman signs in with their account credentials.
3. A new Salesman can use Sign Up. The new account remains pending until an Admin activates it.
4. An Admin manages product and inventory information, maintains staff accounts, and reviews sales records.
5. A Salesman searches the product catalogue, selects products and quantities, and adds them to the cart.
6. The Salesman reviews the cart and proceeds to checkout.
7. The Payment window handles the selected demo payment method.
8. After confirmation, the application records the invoice and its purchased product details, then displays the receipt.

### Role-Based Workflow

```mermaid
flowchart TD
    A[Launch Application] --> B[Sign In]
    B --> C{Account active?}
    C -- No --> D[Access denied / Await Admin approval]
    C -- Yes --> E{User role}
    E -- Admin --> F[Admin Panel]
    E -- Salesman --> G[Salesman Dashboard]
    F --> H[Manage Inventory]
    F --> I[Manage Staff Accounts]
    F --> J[View Sales Report]
    G --> K[Search and Select Products]
    K --> L[Add Items to Cart]
    L --> M[Checkout]
    M --> N[Demo Payment Window]
    N --> O{Confirm payment?}
    O -- No / Cancel --> L
    O -- Yes --> P[Save Invoice and Invoice Details]
    P --> Q[Display Receipt]
```

## System Architecture

The application follows a desktop client-to-database structure:

- **Presentation layer:** Windows Forms provides the Sign In, Admin, Salesman, Invoice, Payment, and Reset Password interfaces.
- **Application logic:** C# handles user interaction, role-based navigation, product and staff operations, cart calculations, demo payment validation, and checkout workflow.
- **Data access layer:** ADO.NET is used by the application to communicate with SQL Server.
- **Database layer:** Microsoft SQL Server stores account, product, invoice, and invoice-detail data.

```mermaid
flowchart TB
    UI[Windows Forms User Interface]
    LOGIC[C# Application Logic]
    PAYMENT[Payment Form / Demo Validation]
    DAL[DataAccess.cs / ADO.NET]
    DB[(Microsoft SQL Server<br/>GroceryStoreDB)]
    UI --> LOGIC
    LOGIC --> PAYMENT
    LOGIC --> DAL
    PAYMENT --> LOGIC
    DAL --> DB
```

## Database Design

The database setup script is located at:

`Database/GroceryStoreDB.sql`

The script creates the `GroceryStoreDB` database and the following four application tables:

| Table | Purpose |
|---|---|
| `UserInfo` | Stores Admin and Salesman account information, roles, and account statuses. |
| `Products` | Stores grocery product and inventory information. |
| `Invoice` | Stores the invoice header, Salesman name, subtotal, grand total, transaction date/time, payment method, and optional demo transaction ID. |
| `InvoiceDetails` | Stores the products, quantities, prices, and line totals associated with an invoice. |

### Main Data Relationships

- One invoice can have multiple invoice-detail records. `InvoiceDetails.InvoiceNo` identifies the invoice to which each detail belongs.
- A product can appear in invoice details for different sales. `InvoiceDetails.ProductID` identifies the product recorded on each detail.
- `UserInfo` stores application accounts and their roles/statuses. The invoice header stores the Salesman name as part of the transaction information.
- The `Invoice` table includes `PaymentMethod` and `TransactionID` fields for recording the selected payment method and, where applicable, the generated demo transaction ID.

The exact primary-key and foreign-key constraints are defined in the SQL setup script. Refer to `Database/GroceryStoreDB.sql` for the executable schema and initial data setup.

## Technology Stack

| Component | Technology |
|---|---|
| Programming language | C# |
| Desktop user interface | Windows Forms |
| UI component library | Guna.UI2.WinForms 2.0.5.1 |
| Framework | .NET Framework 4.7.2 |
| Database | Microsoft SQL Server 2012 or later |
| Database connectivity | ADO.NET |
| IDE | Visual Studio with the .NET desktop development workload |
| Database setup tool | SQL Server Management Studio (SSMS), recommended |

## Setup and Execution

### Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload
- Microsoft SQL Server 2012 or later
- SQL Server Management Studio (SSMS), recommended for running the database script
- NuGet package restore access for the project's dependencies, if they are not already available locally

### 1. Create the Database

1. Open `Database/GroceryStoreDB.sql` in SQL Server Management Studio.
2. Locate **STEP 1 – FIRST ADMIN ACCOUNT** near the beginning of the script.
3. Replace the three `CHANGE_ME` placeholders with the initial Admin User ID, username, and password.
4. Execute the complete SQL script.
5. Keep the configured password private. The current application stores passwords as plain text, so do not reuse a password from another service.

### 2. Configure the SQL Server Connection

Open `GroceryStoreManagementSystem/App.config` and update the `GroceryStoreDB` connection string so that `Data Source` matches the SQL Server instance on your computer.

The supplied configuration uses Windows Authentication:

```xml
<connectionStrings>
    <add name="GroceryStoreDB"
         connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=GroceryStoreDB;Integrated Security=True;Encrypt=False"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

If your SQL Server instance has a different name, replace `.\SQLEXPRESS` with your server/instance name. If you use SQL Server Authentication, configure the appropriate SQL login credentials locally and do not commit real credentials to a public repository.

### 3. Open and Run the Application

1. Open `GroceryStoreManagementSystem.slnx` in Visual Studio.
2. Allow NuGet dependencies to restore if Visual Studio requests it.
3. Confirm that the project references Guna.UI2.WinForms 2.0.5.1.
4. Build the solution.
5. Run the application using **Start** or **F5**.

If your Visual Studio version does not support the `.slnx` solution format, open `GroceryStoreManagementSystem/GroceryStoreManagementSystem.csproj` directly.

## User Roles and Registration Workflow

| Role | Main Access |
|---|---|
| Admin | Product and inventory management, staff account management, registration approval, sales reports, and password reset. |
| Salesman | Product search, cart management, demo checkout, receipt generation, and password reset. |

### Salesman Registration and Approval

1. A new user selects **Sign Up** from the Sign In screen.
2. The application creates a Salesman account with status `Pending`.
3. An Admin opens the **Staff Details** section.
4. The Admin selects the pending account and uses **Change Status** to set it to `Active`.
5. The Salesman can sign in after the account becomes `Active`.

Pending and Inactive accounts cannot sign in. Admins can also create Admin and Salesman accounts directly from Staff Details.

## Project Structure

```text
GroceryStoreManagementSystem/
├── GroceryStoreManagementSystem.slnx
├── Database/
│   └── GroceryStoreDB.sql
├── screenshots/
│   ├── sign-in.jpg
│   ├── admin-inventory.jpg
│   ├── admin-inventory-entry.jpg
│   ├── admin-staff-details-redacted.jpg
│   ├── admin-sales-report.jpg
│   ├── admin-sales-report-payment-update.jpg
│   ├── salesman-cart-filled.jpg
│   ├── salesman-cart-empty.jpg
│   ├── demo-payment-window.jpg
│   ├── cash-receipt.jpg
│   └── cash-receipt-payment-update.jpg
└── GroceryStoreManagementSystem/
    ├── GroceryStoreManagementSystem.csproj
    ├── Admin.cs / Admin.Designer.cs / Admin.resx
    ├── Login.cs / Login.Designer.cs / Login.resx
    ├── Salesmen.cs / Salesmen.Designer.cs / Salesmen.resx
    ├── Invoice.cs / Invoice.Designer.cs / Invoice.resx
    ├── Payment.cs / Payment.Designer.cs / Payment.resx
    ├── ResetPassword.cs / ResetPassword.Designer.cs / ResetPassword.resx
    ├── DataAccess.cs
    ├── Program.cs
    ├── App.config
    ├── packages.config
    └── Properties/ and Resources/
```

The structure above highlights the main files and folders. The repository may contain additional project and resource files required by Visual Studio.

## Known Limitations

- **Demo payment only:** The Payment form does not integrate with any real payment gateway, bank, or mobile financial service. Generated transaction IDs are for demonstration only.
- **Plain-text passwords:** Passwords are currently stored as plain text. This is not suitable for production use; a production system should use a modern password-hashing approach.
- **Discount:** The Discount value is displayed as `0.00`; a discount feature is not implemented.
- **Product deletion:** Product records referenced by existing invoice details may not be removable. Where applicable, set the stock quantity to zero instead.
- This is an academic project and should be reviewed and hardened before real-world deployment.

## License

No license has been added. Unless a license is added to this repository, reuse and redistribution are not automatically granted.
