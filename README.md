# Digital Wallet REST API

A secure, multi-user **Digital Wallet Backend API** built with **ASP.NET Core (.NET 10)**, **Entity Framework Core (Code-First)**, and **SQL Server**. Designed with FinTech-oriented data integrity in mind, the system provides JWT-based authentication, BCrypt password hashing, automatic wallet provisioning, and atomic peer-to-peer fund transfers.

---

## Key Features

* **Authentication & Security:** Stateless authentication using **JWT (JSON Web Tokens)** with Bearer authorization and **BCrypt** password hashing.
* **Automatic Wallet Provisioning:** Automatically generates a unique wallet number (`WAL-XXXXXXXX`) with default `TRY` currency upon user registration.
* **Balance Operations:** Supports authenticated balance inquiries, deposits, and overdraft-protected withdrawals.
* **Atomic Transfers (ACID):** Executes peer-to-peer wallet transfers inside explicit **database transactions** (`BeginTransactionAsync` / `CommitAsync` / `RollbackAsync`) to prevent partial updates or lost funds.
* **Transaction History:** Tracks all `Deposit`, `Withdraw`, and `Transfer` records with `In`/`Out` direction indicators, sorted chronologically.
* **Interactive API Documentation:** Fully documented and testable via **Swagger (OpenAPI 3.0)** with integrated JWT Bearer authorization support.

---

## Tech Stack

| Category | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core Web API (.NET 10.0) |
| **Language** | C# |
| **ORM** | Entity Framework Core (Code-First Migrations) |
| **Database** | Microsoft SQL Server (LocalDB) |
| **Authentication** | JWT Bearer Authentication |
| **Password Hashing** | BCrypt.Net-Next |
| **Documentation** | Swashbuckle / Swagger (OpenAPI 3.0) |

---

## Database Schema

The relational model consists of three core entities managed via EF Core:

* **`Users`**: Stores user credentials (`Id`, `FullName`, `Email`, `PasswordHash`, `CreatedAt`).
* **`Wallets`**: Linked to `Users` via foreign key (`Id`, `UserId`, `WalletNumber`, `Currency`, `Balance`).
* **`Transactions`**: Records all financial movements (`Id`, `SenderWalletId`, `ReceiverWalletId`, `Amount`, `Type`, `Description`, `CreatedAt`).

---

## API Endpoints

### Authentication (`/api/Auth`)

| Method | Endpoint | Auth | Description |
| :--- | :--- | :---: | :--- |
| `POST` | `/api/Auth/register` | No | Registers a new user and automatically creates a wallet |
| `POST` | `/api/Auth/login` | No | Authenticates user credentials and returns a JWT token |

### Wallet Operations (`/api/Wallet`)

| Method | Endpoint | Auth | Description |
| :--- | :--- | :---: | :--- |
| `GET` | `/api/Wallet/me` | Yes | Retrieves the authenticated user's wallet details and balance |
| `POST` | `/api/Wallet/deposit` | Yes | Deposits funds into the user's wallet |
| `POST` | `/api/Wallet/withdraw` | Yes | Withdraws funds with insufficient-balance validation |
| `POST` | `/api/Wallet/transfer` | Yes | Performs an atomic transfer to another wallet number |
| `GET` | `/api/Wallet/transactions` | Yes | Lists all incoming and outgoing transactions (newest first) |

---

## Project Structure

```text
DigitalWalletAPI/
├── Controllers/
│   ├── AuthController.cs
│   └── WalletController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── AmountDto.cs
│   ├── LoginDto.cs
│   ├── RegisterDto.cs
│   └── TransferDto.cs
├── Migrations/
├── Models/
│   ├── Transaction.cs
│   ├── User.cs
│   └── Wallet.cs
├── screenshot/
│   ├── ss1.png
│   ├── ss2.png
│   ├── ss3.png
│   └── ss4.png
├── appsettings.json
├── Program.cs
└── README.md
```

---

## Screenshots

### 1. Swagger UI Overview & Schemas
![Swagger Overview](screenshot/ss1.png)

### 2. User Login & JWT Token Generation
![JWT Login](screenshot/ss2.png)

### 3. Atomic Wallet-to-Wallet Transfer
![Wallet Transfer](screenshot/ss3.png)

### 4. Transaction History
![Transaction History](screenshot/ss4.png)

---

## Getting Started

### Prerequisites
* [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
* SQL Server or SQL Server Express LocalDB
* Visual Studio 2022+ (or VS Code / Rider)

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone [https://github.com/leventgcode/Digital_Wallet_API.git](https://github.com/leventgcode/Digital_Wallet_API.git)
   cd Digital_Wallet_API
   ```

2. **Configure `appsettings.json`**
   Update the database connection string and JWT settings in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DigitalWalletDb;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "JwtSettings": {
       "SecretKey": "YOUR_SUPER_SECRET_KEY_AT_LEAST_32_CHARACTERS",
       "Issuer": "DigitalWalletAPI",
       "Audience": "DigitalWalletUsers"
     }
   }
   ```

3. **Apply Database Migrations**
   Run the following command in Package Manager Console (or terminal):
   ```bash
   dotnet ef database update
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```
   Open Swagger UI in your browser:
   ```text
   https://localhost:7247/swagger
   ```

---

## License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.
