# Auth Microservice

A lightweight **Authentication & Authorization microservice** built with **.NET 8**.
This service provides **user registration, login, JWT authentication, and token validation** for use in a microservices architecture.


## 📖 Features

* User registration with email & password
* Secure login with JWT authentication
* Custom error handling middleware
* Swagger API documentation
* Ready for deployment on **Render** 


## ⚙️ Tech Stack

* [.NET 8](https://dotnet.microsoft.com/)
* ASP.NET Core Web API
* Entity Framework Core (with PostgreSQL)
* JWT (JSON Web Token) authentication
* Swagger (Swashbuckle)


## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/breezeconcept/Careers-Authentication-Microsevice.git
cd Careers-Authentication-Microsevice
```

### 2. Navigate into the API Project

```bash
cd src/AuthSystem.API
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Set up Database 

If you are using **EF Core with migrations**:

```bash
dotnet ef database update
```

### 5. Run Locally

```bash
dotnet run
```

By default, the API will run at:
👉 [https://localhost:5216](https://localhost:5216) (HTTPS)
👉 [http://localhost:5216](http://localhost:5216) (HTTP)


## 📡 Environment Variables

The service requires some environment variables to run properly.
Create a `.env` file (or configure in **Render/your cloud provider**) with:

```env
JWT__Secret=your_super_secret_key_here
JWT__Issuer=AuthSystem
JWT__Audience=AuthSystemUsers
ConnectionStrings__DefaultConnection=your_database_connection_string
```

*(Use a strong secret key – at least 32 characters.)*


## 🧪 Testing with Swagger

1. Once running, open Swagger UI at:
   👉 [https://localhost:5001/swagger](https://localhost:5216/swagger)

2. You’ll see all available endpoints. Common ones include:

   * **POST** `/api/auth/register` – Register new user
   * **POST** `/api/auth/login` – Login and receive JWT token


## 🛡️ Authentication Flow

1. **Register** – User signs up with email + password
2. **Login** – User provides credentials, service issues JWT
3. **Use JWT** – Client includes token in `Authorization: Bearer <token>` header
4. **Verify** – Middleware checks token validity for each request


## 🌐 Deployment (Render)

1. Push to GitHub
2. Create new Render **Web Service**
3. Connect repository
4. Set **Build Command**:

   ```bash
   dotnet publish -c Release -o out
   ```
5. Set **Start Command**:

   ```bash
   dotnet out/AuthSystem.API.dll
   ```
6. Add environment variables in Render dashboard (`PORT`, `JWT__Secret`, etc.)

Swagger will be available at:
👉 `https://your-service.onrender.com/swagger`


## 📜 License

MIT License – feel free to use and adapt.


