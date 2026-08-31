
# Personal Finance Budgeting

A full-stack personal finance application built with **C#, ASP.NET Core, React, and PostgreSQL**.

The application is designed to help users manage their finances through checking and savings accounts, track transactions, and manage deposits and withdrawals through a simple, responsive interface.

## Features

* Checking and savings account management
* View account balances
* Deposit money into an account
* Withdraw money from an account
* Transaction history
* Deposit and withdrawal transaction tracking
* Money transfers between accounts
* Interactive transaction history
* REST API for account operations
* React frontend connected to an ASP.NET Core backend
* Input handling and validation
* Service-based backend architecture


## Tech Stack

### Frontend

* React
* JavaScript
* HTML5
* CSS3
* Vite

### Backend

* C#
* ASP.NET Core
* REST API
* Entity Framework Core

### Database

* PostgreSQL

### Development Tools

* Git
* GitHub
* Visual Studio
* Visual Studio Code

## Project Architecture

The application follows a separation between the frontend, API, services, models, and database.

```text
React Frontend
      ↓
ASP.NET Core REST API
      ↓
Controllers
      ↓
Services
      ↓
Entity Framework Core
      ↓
PostgreSQL
```

## Current Functionality

The application currently allows users to view their accounts and account balances through the React frontend.

Account operations are handled through the ASP.NET Core API, including deposits and withdrawals.

Transactions are recorded with information such as:

* Transaction amount
* Date
* Payee
* Description
* Transaction type

The frontend communicates with the backend through REST API requests and updates the interface when account information changes.



## Project Structure

```text
PersonalFinance/
│
├── PersonalFinanceBudgeting.API/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Program.cs
│   └── appsettings.json
│
└── PersonalFinanceBudgeting.Frontend/
    ├── src/
    │   ├── components/
    │   ├── assets/
    │   ├── App.jsx
    │   └── main.jsx
    ├── package.json
    └── vite.config.js
```

## Running the Project

### Backend

Navigate to the API directory:

```bash
cd PersonalFinanceBudgeting.API
```

Run the ASP.NET Core API:

```bash
dotnet run
```

The API runs locally using ASP.NET Core.

### Frontend

Open another terminal and navigate to the frontend:

```bash
cd PersonalFinanceBudgeting.Frontend
```

Install the dependencies:

```bash
npm install
```

Start the React development server:

```bash
npm run dev
```

The frontend will then be available through the local Vite development server.


## Future Improvements

Planned improvements include:

* User authentication
* Improved error handling
* Additional validation
* Financial summaries and analytics
* Improved responsive design
* Automated testing
* Deployment to a cloud platform
* AI Chat bot (navigation and advice)

## Author

**Stanley Khumalo**

Software Engineering | C#/.NET | React | SQL | UX Design

<img width="825" height="616" alt="deposit" src="https://github.com/user-attachments/assets/3c4a823b-f381-4f4f-8f80-26dccfc9aa09" />
<img width="748" height="614" alt="personal finance" src="https://github.com/user-attachments/assets/f887a45a-9b68-459b-8186-3e5531216cf5" />

[GitHub](https://github.com/stankhumalo)
