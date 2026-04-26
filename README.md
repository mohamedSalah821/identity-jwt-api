# identity-jwt-api 🔐

ASP.NET Core Web API implementing **JWT Authentication** and **Role-Based Authorization** using **ASP.NET Core Identity**.

---

## 🚀 Features

- User Registration & Login
- JWT Token Generation
- Role-Based Authorization (Admin / Student)
- ASP.NET Core Identity Integration
- Secure Authentication using HMAC SHA256
- Global Exception Handling via Filters
- Token Expiration Control

---

## 🧱 Tech Stack

- ASP.NET Core Web API (.NET 7/8)
- Entity Framework Core
- ASP.NET Core Identity
- JWT Bearer Authentication
- SQL Server

---

## 🔐 Authentication Flow

1. Register a new user:
   POST /api/Account/Register

2. Login with credentials:
   POST /api/Account/Login

3. Receive JWT Token

4. Use token in requests:
   Authorization: Bearer YOUR_TOKEN

---

## 👥 Roles

The system supports:

- Admin 👑
- Student 🎓

### Example usage:

[Authorize(Roles = "Admin")]

[Authorize(Roles = "Student")]

---

## 📡 API Endpoints

### 🔓 Account Controller

| Method | Endpoint | Description |
|------|--------|------------|
| POST | /api/Account/Register | Register new user |
| POST | /api/Account/Login | Login and get JWT token |

---

### 🔐 Test Controller

| Method | Endpoint | Access |
|------|--------|--------|
| GET | /api/Test/public | Public |
| GET | /api/Test/auth | Authenticated users |
| GET | /api/Test/student | Student only |
| GET | /api/Test/admin | Admin only |

---

## 🧾 Example JWT Payload

{
  "nameid": "user-id",
  "name": "username",
  "email": "user@email.com",
  "role": "Admin",
  "iss": "WepApi-Lab",
  "aud": "WepApi-LabClients",
  "exp": 1777209315
}

---

## ⚙️ Setup

### 1. Clone repository

git clone https://github.com/mohamedSalah821/identity-jwt-api

---

### 2. Update database

Update-Database

---

### 3. Run project

dotnet run

---

## 🧠 Notes

- Password policy is simplified for learning purposes
- JWT Secret Key should be stored securely in production (not in appsettings.json)
- Global exception handling is implemented using filters

---

## 👨‍💻 Author

Mohamed Salah
