# 🏥 Smart Clinic Management System

A complete backend system built with ASP.NET Core Web API following Clean Architecture principles. The system manages clinic operations including patients, doctors, appointments, medical records, and prescriptions with secure authentication and role-based access control.

## 🚀 Project Overview
Smart Clinic is a RESTful API system designed to digitize clinic workflows and provide a scalable backend for healthcare management.

It includes:
- Authentication & Authorization (JWT + Refresh Token)
- Patient Management
- Doctor Management
- Appointment Scheduling
- Medical Records
- Prescription Management

## 🛠 Tech Stack
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server
- JWT Authentication
- Refresh Token Mechanism
- BCrypt Password Hashing
- Clean Architecture
- Repository & Unit of Work Pattern
- Swagger (OpenAPI)
- Docker (Optional Support)

## 🏗 Architecture
- SmartClinic.API → Presentation Layer
- SmartClinic.Application → Business Logic Layer
- SmartClinic.Domain → Core Entities
- SmartClinic.Infrastructure → Data Access Layer

## 🔐 Authentication
Login endpoint:
POST /api/Auth/login

Returns:
- JWT Token
- Refresh Token
- Expiration Time
- User Info

Usage:
Authorization: Bearer <token>

## 🔄 Refresh Token
POST /api/Auth/refresh-token

Body:
{
  "token": "access_token",
  "refreshToken": "refresh_token"
}

## 👥 Roles
- Admin → Full system control
- Doctor → Medical operations
- Receptionist → Patients & appointments

## 📌 Features
### Patients:
- Create, update, search, soft delete

### Doctors:
- Profile management & specialization

### Appointments:
- Book, cancel, reschedule, status tracking

### Medical Records:
- Create and view patient history

### Prescriptions:
- Linked to medical records with multiple medicines support

## 📡 Swagger
https://localhost:{PORT}/swagger

## ▶️ Run Project
1- Clone repo
git clone https://github.com/hamadasayedmo/SmartClinic/

2- Update connection string in appsettings.json

3- Run migrations
update-database 

4- Run project
dotnet run

## 🐳 Docker 
docker-compose up --build

Includes:
- SQL Server
- API Container

## 📊 Highlights
- ✔ Clean Architecture
- ✔ JWT Authentication
- ✔ Refresh Token Support
- ✔ RESTful API Design
- ✔ Role-Based Access Control
- ✔ Swagger Documentation
- ✔ Docker Ready

## 👨‍💻 Created By
Hamada Sayed Mohamed
### Backend Developer (.NET)

