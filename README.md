# Custom PC Selling Portal 🖥️⚡

A full-stack desktop application built with **VB.NET** and **MySQL** that allows users to customize, buy, and sell high-performance PCs. The platform features dedicated dashboards for Buyers and Sellers, dynamic hardware configuration, and real-time sales analytics.

## 🚀 Features

* **Role-Based Access Control:** Secure login system differentiating between Buyers, Sellers, and Admins.
* **Buyer Dashboard:** Browse available PC parts, customize builds (CPU, GPU, RAM, Storage), and place orders.
* **Seller Analytics Dashboard:** Real-time metrics tracking Total Revenue, Units Sold, and Top Sellers via a dynamic leaderboard.
* **Modern UI/UX:** Styled with a sleek, high-contrast "Cyberpunk/Neon" aesthetic for a premium feel.
* **Relational Database:** Robust backend powered by MySQL with normalized tables (`Users`, `PC_Build`, `Transaction_Log`).

## 🛠️ Tech Stack

* **Frontend:** Windows Forms (WinForms)
* **Language:** Visual Basic .NET (VB.NET)
* **Database:** MySQL
* **Tools:** Visual Studio, Git

## ⚙️ Setup Instructions

1. **Database Configuration:**
   * Install MySQL Server.
   * Run the `schema_mysql.sql` script to generate the database and tables.
2. **Application Setup:**
   * Open the project in Visual Studio.
   * Update the connection string in `DatabaseHelper.vb` with your local MySQL credentials.
   * Run the application (`F5`).

---
*Developed as an academic software engineering project.*
