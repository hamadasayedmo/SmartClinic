# 🏥 Smart Clinic Management System

A production-ready backend system built using ASP.NET Core Web API for managing clinic operations including patients, doctors, appointments, medical records, and prescriptions.

---

## 🚀 Features

### 🔐 Authentication
- User Registration & Login
- JWT Authentication
- Refresh Token Support
- Role-Based Access Control (Admin / Doctor / Receptionist)

### 🧑‍⚕️ Patient Management
- Create / Update / Search Patients
- Soft Delete Support
- Patient History Tracking

### 👨‍⚕️ Doctor Management
- Doctor Profile Management
- Specialization Handling
- Schedule Viewing

### 📅 Appointment System
- Book / Cancel / Reschedule Appointments
- Doctor Availability Validation
- Appointment Status Tracking

### 📄 Medical Records
- Create Medical Records
- Link to Patient & Doctor
- Full Patient History

### 💊 Prescription Module
- Create Prescriptions linked to Medical Records
- Multiple medicine entries support
- Update & Retrieve prescriptions

---

## 🏗 Architecture

The project follows **Clean Architecture**:

- SmartClinic.API (Presentation Layer)
- SmartClinic.Application (Business Logic)
- SmartClinic.Domain (Core Entities)
- SmartClinic.Infrastructure (Data Access)

---

## 🛠 Tech Stack

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt Password Hashing
- Clean Architecture
- Repository & Unit of Work Pattern
- Swagger API Documentation
- Docker Support (Optional)

---

## 🔐 Authentication Flow

1. User logs in via `/api/Auth/login`
2. System returns:
   - JWT Token
   - Refresh Token
   - Expiration Time
3. Token is used in all secured endpoints:
