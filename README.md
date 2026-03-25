# Users Management Application

A simple full-stack Users Management app built with **ASP.NET Core 8**, **Entity Framework Core**, and **SQL Server (SQLEXPRESS)**.

---

## Tech Stack

| Layer      | Technology                          |
|------------|-------------------------------------|
| Backend    | ASP.NET Core 8 Web API              |
| ORM        | Entity Framework Core 8             |
| Database   | SQL Server (SQLEXPRESS)             |
| Frontend   | HTML5 · CSS3 · Vanilla JavaScript   |

---

## Project Structure

```
UsersApp/
├── UsersApp.sln
├── README.md
├── Backend/
│   └── UsersApi/
│       ├── Controllers/
│       │   └── UsersController.cs   ← GET /users · POST /users
│       ├── Data/
│       │   └── AppDbContext.cs      ← EF Core DbContext
│       ├── Models/
│       │   └── User.cs              ← User entity + CreateUserDto
│       ├── wwwroot/
│       │   └── index.html           ← Frontend (served by API)
│       ├── Program.cs               ← App entry point
│       ├── appsettings.json         ← Connection string
│       └── UsersApi.csproj
└── Frontend/
    └── index.html                   ← Standalone frontend
```

---

## Prerequisites

Make sure the following are installed before running the project:

| Tool | Download |
|------|----------|
| .NET 8 SDK | https://dotnet.microsoft.com/download |
| SQL Server Express | Already installed (DESKTOP-FO2BC2P\SQLEXPRESS) |
| SSMS 20.0 | For viewing/querying the database (optional) |

---

## Database Configuration

The connection string is in `Backend/UsersApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-FO2BC2P\\SQLEXPRESS;Database=Forus;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

> **No manual database setup needed.**  
> EF Core automatically creates the `Users` table inside the `Forus` database on first run.

---

## How to Run

### Step 1 — Open a terminal and navigate to the API project

```bash
cd Backend/UsersApi
```

### Step 2 — Restore NuGet packages

```bash
dotnet restore
```

### Step 3 — Run the application

```bash
dotnet run
```

You will see output like:

```
Now listening on: http://localhost:5000
```

### Step 4 — Open the app in your browser

```
http://localhost:5000
```

The frontend loads automatically — you can view users and add new ones right away.

---

## API Endpoints

### GET /users

Returns all users (newest first).

```
GET http://localhost:5000/users
```

**Response `200 OK`:**
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john@email.com",
    "createdAt": "2024-01-15T10:30:00Z"
  }
]
```

---

### POST /users

Creates a new user.

```
POST http://localhost:5000/users
Content-Type: application/json
```

**Request body:**
```json
{
  "name": "Sara Ahmed",
  "email": "sara@email.com"
}
```

**Responses:**

| Status | Meaning |
|--------|---------|
| `201 Created` | User was created successfully |
| `400 Bad Request` | Validation error (name or email missing/invalid) |
| `409 Conflict` | A user with that email already exists |

---

## Database Schema

EF Core generates this table automatically:

```sql
CREATE TABLE [dbo].[Users] (
    [Id]        INT            IDENTITY(1,1)  NOT NULL,
    [Name]      NVARCHAR(100)                 NOT NULL,
    [Email]     NVARCHAR(150)                 NOT NULL,
    [CreatedAt] DATETIME2      DEFAULT GETUTCDATE() NOT NULL,
    CONSTRAINT [PK_Users]       PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Users_Email] UNIQUE ([Email])
);
```

---

## Verify in SSMS 20.0

1. Open **SQL Server Management Studio 20.0**
2. Connect with:
   - **Server name:** `DESKTOP-FO2BC2P\SQLEXPRESS`
   - **Authentication:** Windows Authentication
3. Navigate to: **Databases → Forus → Tables → dbo.Users**
4. Right-click → **Select Top 1000 Rows** to see the data

---

## Frontend Features

- **View Users** — lists all users with name, email, and date added
- **Add User** — form with client-side + server-side validation
- **Duplicate email** detection with clear error messages
- **Toast notifications** on success or error
- **Live update** — new user appears instantly without page reload

---

## Running the Standalone Frontend

If you want to open the frontend without the .NET server serving it:

1. Start the API with `dotnet run`
2. Open `Frontend/index.html` directly in your browser

> CORS is pre-configured in `Program.cs` to allow this.

---

## Build for Production

```bash
cd Backend/UsersApi
dotnet publish -c Release -o ./publish
cd publish
dotnet UsersApi.dll
```
