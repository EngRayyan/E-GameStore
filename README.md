# E-GameStore API 

A RESTful backend Web API for managing an online game store, built with **ASP.NET Core**, **Entity Framework Core**, and **SQL Server**.  
This project was developed to practice real-world backend architecture, authentication, role-based authorization, and relational database design.

##  Tech Stack
* **Framework:** ASP.NET Core Web API (.NET)
* **ORM:** Entity Framework Core (Code-First)
* **Database:** Microsoft SQL Server
* **Authentication & Security:** JWT (JSON Web Tokens), BCrypt.Net (Password Hashing), Role-Based Authorization

##  Key Features
* **Authentication & Authorization:**
  * User Registration & Login with hashed passwords using `BCrypt`.
  * JWT token generation with `NameIdentifier`, `Name`, and `Role` claims.
  * Role-based access control (`Admin` vs. `User`) protecting sensitive endpoints.
* **Games Management (`GameController`):**
  * Full CRUD operations (Create, Read, Update, Delete).
  * Dynamic filtering endpoint (`GetGameByFiltering`) by `QRCode`, `gameName`, and `price` using LINQ Left Joins (`DefaultIfEmpty`).
  * Relational mapping with `LookUp` categories and `User` ownership.
* **Users Management (`UserController`):**
  * Admin-only user listing and retrieval (`GetAllUsers`, `GetUserById`).
  * Protected account update and deletion preventing unauthorized access to other users' accounts (IDOR protection).
  * DTO mapping to ensure sensitive data like `hashedPassword` is never exposed.
* **Database Design:**
  * Unique indexes on `username` and `email`.
  * Pre-seeded `LookUp` game categories and a default local Admin account via `HasData`.

## 📡 Main API Endpoints

### Auth (`/api/Auth`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Auth/register` | Register a new user | Public |
| `POST` | `/api/Auth/login` | Authenticate user and return JWT token | Public |

### Games (`/api/Game`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Game/AllGames` | Get all games with category details | Authorized |
| `GET` | `/api/Game/GetGameByFiltering` | Filter games via query parameters | Authorized |
| `POST` | `/api/Game/CreateGame` | Add a new game | Authorized |
| `PUT` | `/api/Game/UpdateGame/{QRCode}` | Update an existing game | Authorized |
| `DELETE` | `/api/Game/DeleteGame/{QRCode}` | Delete a game | Authorized |

### Users (`/api/User`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/User/GetAllUsers` | List all users | Admin Only |
| `GET` | `/api/User/GetUserById/{id}` | Get user by ID | Admin Only |
| `PUT` | `/api/User/UpdateUser/{id}` | Update user account | Admin / Owner |
| `DELETE` | `/api/User/DeleteUser/{id}` | Delete user account | Admin / Owner |

