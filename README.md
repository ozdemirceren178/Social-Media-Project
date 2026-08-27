# 🌐 Social Media Project

A social media web application developed with C# and .NET, designed with a layered architecture to provide a maintainable, scalable, and modular application structure. The project focuses on implementing common social media functionalities while following software architecture principles such as Separation of Concerns, Dependency Injection, layered architecture, validation, and reusable business components.

## 🚀 Project Overview
This project is a full-stack social media application built on the .NET ecosystem. The application is structured into separate layers for business logic, data access, entities, core services, web presentation, and API operations. This structure makes the application easier to maintain, test, and extend.

## ✨ Features
* 👤 User management
* 🔐 User authentication and authorization
* 📝 Social media content management
* 👥 User interaction and social features
* 🔎 User and content operations
* 🌐 RESTful Web API
* ✅ Server-side validation
* 💉 Dependency Injection
* 🧩 Modular business layer
* 🗄️ Database operations with Entity Framework Core
* 🔄 Database migrations
* 🏗️ Layered application architecture

## 🛠️ Technologies

* **Backend:** C#, .NET / ASP.NET Core, ASP.NET MVC, Web API, Entity Framework Core
* **Database:** Microsoft SQL Server, Entity Framework Core Migrations
* **Architecture & Design:** Layered Architecture, Dependency Injection (Autofac), FluentValidation, DTO Pattern, Cross-Cutting Concerns, Interception
* **Development Tools:** Visual Studio, Git, GitHub, SQL Server Management Studio

## 🏗️ Project Architecture
The project follows a layered architecture where each layer has a specific responsibility.

```text
Social-Media-Project
│
├── Core
│   ├── DataAccess
│   ├── Entities
│   ├── Services
│   ├── CrossCuttingConcerns
│   ├── DependencyResolves
│   ├── Interception
│   └── Utilities
│
├── EntitiesLayer
│   ├── Models
│   ├── DTOs
│   └── Concrete
│
├── DataAccessLayer
│   ├── Abstract
│   ├── Concrete
│   └── Migrations
│
├── BusinessLayer
│   ├── Abstract
│   ├── Concrete
│   ├── ValidationRules
│   ├── BusinessAspect
│   └── DependencyResolves
│
├── Web_Api
│
└── Web_Presentation
