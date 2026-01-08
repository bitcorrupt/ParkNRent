# ParkNRent 🚗💨

> **Drive. Park. Repeat.** > A comprehensive Vehicle Rental and Parking Management System built with C# and Microsoft SQL Server.

## 📖 Project Overview
**ParkNRent** is a desktop application designed to digitize the operations of vehicle rental agencies and parking facilities. It transitions traditional manual record-keeping into a centralized digital system.

The system serves two main purposes:
1. **Vehicle Rentals:** Managing a fleet of cars, bikes, and trucks, including rental tracking and dynamic fee calculations.
2. **Smart Parking:** A visual "Control Center" that shows real-time slot occupancy (Free vs. Occupied).

This project was developed to demonstrate **Object-Oriented Programming (OOP)** principles and strict **3-Tier Layered Architecture** (UI, Business Logic, and Data Access Layers).

---

## ✨ Key Features

### 🔐 User Authentication
- Secure login for **Administrators** (Full Access) and **Customers** (Limited Access).
- Role-based navigation to ensure security.

### 🚙 Fleet Management
- Administrators can **Add, Update, and Remove** vehicles from the inventory.
- Tracks specific attributes for different vehicle types (e.g., *Load Capacity* for trucks, *Helmet Status* for bikes).

### 📅 Rental System
- **Dynamic Billing:** Automatically calculates fees based on hourly rates and rental duration.
- **Availability Tracking:** Prevents double-booking by updating vehicle status to "Rented" instantly.

### 🅿️ Smart Parking Grid
- Visual representation of parking slots (Grid View).
- **Real-time Status:** Slots turn **Red** when occupied and **Green** when free.

---

## 🏗️ Architecture & Technology

The system is built on a **Multi-Layer Architecture** to ensure modularity and scalability.

### **Tech Stack**
* **Language:** C# (.NET Framework)
* **UI Framework:** Windows Forms (WinForms)
* **Database:** Microsoft SQL Server
* **Connectivity:** ADO.NET (System.Data.SqlClient).

### **Design Pattern: 3-Tier Architecture**
1.  **Presentation Layer (UI):** Handles user input and visualizes data (Forms & Grids).
2.  **Business Logic Layer (BLL):** Validates rules (e.g., *Time cannot be negative*) and performs calculations.
3.  **Data Access Layer (DAL):** The only layer that executes SQL queries (CRUD operations).

---

## 🧠 OOP Concepts Applied
This project is a practical implementation of core OOP pillars:
* **Encapsulation:** Using private fields and public properties to protect data integrity.
* **Inheritance:** `Car`, `Bike`, and `Truck` classes inherit from the base `Vehicle` class to reduce code redundancy.
* **Polymorphism:**
    * *Static:* Method overloading for search functions.
    * *Dynamic:* Method overriding for calculating unique costs per vehicle type.
* **Abstraction:** Using abstract base classes for users and transactions.

---

## 🚀 How to Run

1.  **Clone the Repository:**
    ```bash
    git clone [https://github.com/bitcorrupt/ParkNRent.git](https://github.com/bitcorrupt/ParkNRent.git)
    ```
2.  **Database Setup:**
    * Open **SQL Server Management Studio (SSMS)**.
    * Run the provided database script or create the `Vehicles` and `Rentals` tables manually.
    * Update the **Connection String** in `DbConnection.cs` to match your local server instance.
3.  **Build & Run:**
    * Open the solution file (`.sln`) in **Visual Studio**.
    * Press **Start** to run the application.

---

## 👥 Contributors
* **Kashaf Jan** 
* **Zainab Farooq** 
***Bisma Nawaz** 

> *Project supervised by Ms. Rimsha Afzal, UET Lahore.*
