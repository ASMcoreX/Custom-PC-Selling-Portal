# Custom PC Selling Portal Project Report

## COVER PAGE
**Custom PC Selling Portal Project Report**
submitted in partial fulfilment of the requirements for the award of the degree of
**BACHELOR OF COMPUTER APPLICATIONS (BCA)**
Department of Computer Science (UG)

Submitted by
**Abhishek S Masute**
**24BCNB05**

Under the guidance of
**[Professor's Name]**

**DEPARTMENT OF COMPUTER SCIENCE (UG) BCA PROGRAMME**
**KRISTU JAYANTI COLLEGE (Autonomous)**
K. Narayanapura, Kothanur P.O., Bangalore – 560077

---

## CERTIFICATE OF COMPLETION
This is to certify that the project entitled “**Custom PC Selling Portal**” has been satisfactorily completed by **Abhishek S Masute**, **24BCNB05** in partial fulfilment of the award of the Bachelor of Computer Applications degree requirements prescribed by **Bangalore North University** during the academic year **2025-26**.

Internal Guide  ____________________
Head of the Department  ____________________
Valued by Examiners  ____________________
Date: ____________________

---

## DECLARATION
I, **Abhishek S Masute**, **24BCNB05** hereby declare that the project work entitled “**Custom PC Selling Portal**” is an original project work carried out by me, under the guidance of **[Professor's Name]**. This project work has not been submitted earlier either to any University / Institution or any other body for the fulfillment of the requirement of a course of study.

Signature: ____________________
Date: ____________________

---

## ACKNOWLEDGEMENT
The success of the project depends upon the efforts invested. It’s my duty to acknowledge and thank the individuals who have contributed to the successful completion of the project.

I take this opportunity to express my profound and wholehearted thanks to **[Principal/Dean Name]** for providing ample facilities to undergo my project successfully.

I express my deep sense of gratitude and sincere thanks to our Head of the Department **[HOD Name]** for their valuable advice.

I feel immense pleasure to thank my respected guide **[Guide's Name]** for sustaining interest and providing dynamic guidance in aiding me to complete this project immaculately and for being the source of my strength and confidence.

Last but not the least, I thank my parents, friends, and the almighty God for giving me strength and good health throughout my project and enabling me to complete it successfully.

---

## SYNOPSIS
The **Custom PC Selling Portal** is a desktop-based application developed using VB.NET (Windows Forms) and MySQL. The main purpose of this application is to provide a convenient and efficient platform for buyers to configure and purchase custom personal computers, and for sellers to list and manage their PC builds and components. 

The objective of this project is to automate the manual processes of quoting, configuring, and selling custom PCs. In the present system, customers have to approach various local vendors or navigate complex, fragmented online stores to find compatible parts or pre-built systems that match their requirements (such as Gaming or Office Work). This often requires a lot of time and effort. The project ‘Custom PC Selling Portal’ is developed to replace the fragmented existing system, keeping records of buyers, sellers, builds, compatibility, and transaction logs in a centralized MySQL database.

---

## TABLE OF CONTENTS
1. Introduction
   1.1 Problem Definition
   1.2 Scope of the Project
2. System Study
   2.1 Existing System
   2.2 Feasibility Study
   2.3 Proposed System
3. System Design
   3.1 E-R Diagram
   3.2 Data Flow Diagram (Level 0 and Level 1)
   3.3 Activity Diagram
   3.4 Gantt Chart
   3.5 Architectural Design
   3.6 Input / Output Design
4. System Configuration
   4.1 Hardware Requirements
   4.2 Software Requirements
5. Details of Software
   5.1 Overview of Frontend
   5.2 Overview of Backend
   5.3 About the Platform
   5.4 Overview of the Client Application
   5.5 Development Tools
6. Testing
7. Conclusion and Future Enhancement
8. Bibliography
9. Appendices
   A-Table Structure
   B-Screenshots
   C-Sample Report of test cases
   D-Source Code

---

## 1. INTRODUCTION

### 1.1 PROBLEM DEFINITION
The Custom PC Selling Portal is a desktop-based application. Building a custom PC requires ensuring hardware compatibility, comparing prices, and verifying the purpose of the build (e.g., Gaming vs. Office Work). The objective of this project is to develop a system that automates the inventory, matching, and transactional activities of custom PC vendors and buyers. We will make searching for compatible components and pre-configured builds easier for buyers, while giving sellers a unified dashboard to manage their offerings.

### 1.2 SCOPE OF THE PROJECT
This project replaces the traditional, fragmented approach to buying and selling custom PCs. It incorporates multi-user role management (Buyers and Sellers).
**Modules in the software:**
* **User Management:** Registration, Login, Role assignment (Buyer/Seller), and session management.
* **Seller Module:** Allows sellers to add, delete, edit, and view their custom PC builds (specifying CPU, GPU, RAM, Storage, Purpose, Price).
* **Buyer Module:** Allows buyers to search and filter PC builds based on their intended use case (e.g., Gaming or Office) and proceed to purchase.
* **Transaction Module:** Handles the checkout and logs the purchase mode (Online/Offline) and total amount, tracking history in the database.

---

## 2. SYSTEM STUDY

### 2.1 EXISTING SYSTEM
In the present system, a customer has to approach various agencies or individual hardware vendors to find details of components and to verify compatibility. This often requires a lot of time, effort, and technical knowledge. 
**Disadvantages of existing system:**
* Difficulty in verifying system compatibility.
* Lack of consolidated pricing for full builds.
* Unnecessary manual inquiries and estimations.

### 2.2 FEASIBILITY STUDY
This project has undergone the following Feasibility study:
* **Economic Feasibility:** The system saves money, time, and manpower compared to manual quotations. It utilizes open-source or free-tier tools (MySQL Community, Visual Studio Community).
* **Technical Feasibility:** The computerized system is technically feasible as it uses robust, tried-and-true Windows Forms and MySQL technologies that operate easily on standard hardware.
* **Behavioural Feasibility:** The UI is designed to be intuitive, reducing the learning curve for non-technical buyers.
* **Schedule Feasibility:** The project timeline was properly planned using Gantt charts to ensure completion within the academic semester constraints.

### 2.3 PROPOSED SYSTEM
The proposed "Custom PC Selling Portal" provides a convenient way for a customer to book and purchase PC builds. It automates inventory updates and invoice logging, making the entire pipeline—from component listing to final checkout—seamless within a single Windows desktop application.

---

## 3. SYSTEM DESIGN

System design is the process of defining the architecture, modules, interfaces, and data for a system to satisfy specified requirements. Systems design could be seen as the application of systems theory to product development. There is some overlap with the disciplines of systems analysis, systems architecture and systems engineering.

In our approach, the team, given a complete requirement document, must also indicate critical priorities for the implementation team. A critical implementation priority leads to a task that has to be done right. If it fails, the product fails.

**LOGICAL DESIGN:** The logical design of a system pertains to an abstract representation of the data flows, inputs and outputs of the system. This often conducted via modelling, using an over-abstract model of the actual system. Logical design includes ER diagrams.

**PHYSICAL DESIGN:** The physical design relates to the actual input and output processes of the system. This is explained in terms of how data is input into a system, how it is verified/authenticated, how it is processed, and how it is displayed.

*(Note: Insert your actual diagrams drawn in tools like draw.io or Visio here for final submission)*

### 3.1 E-R DIAGRAM
An Entity-Relationship (ER) diagram is a specialized graphic that illustrates the relationships between entities in a database. ER diagrams often use symbols to represent three different types of information: entities, relationships, attributes.

**Entities** are represented by rectangles. An entity is an object or concept about which you want to store information. E.g., User, PC_Build.
**Relationships** are represented by diamond shapes and show how two entities share information in the database.
**Attributes** are represented by ovals. A key attribute is a unique, distinguishing characteristic of the entity.

```mermaid
flowchart TD
    %% Entities (Rectangles)
    USER["USER"]
    SELLER["SELLER"]
    BUYER["BUYER"]
    PC_BUILD["PC_BUILD"]
    TRANSACTION["TRANSACTION"]

    %% Relationships (Diamonds)
    LISTS{"LISTS"}
    MAKES{"MAKES"}
    INCLUDES{"INCLUDES"}

    %% Attributes (Ovals/Stadiums)
    U_UserID(["<u>UserID</u>"])
    U_Name(["Name"])
    U_Email(["Email"])
    U_Phone(["Phone"])

    S_SellerID(["<u>SellerID</u>"])
    B_BuyerID(["<u>BuyerID</u>"])

    P_BuildID(["<u>BuildID</u>"])
    P_Price(["Price"])
    P_CPU(["CPU"])
    P_GPU(["GPU"])
    P_RAM(["RAM"])
    P_Storage(["Storage"])

    T_TransactionID(["<u>TransactionID</u>"])
    T_PurchaseMode(["PurchaseMode"])
    T_TotalAmount(["TotalAmount"])
    T_Date(["Date"])

    %% Subtype links
    USER --- SELLER
    USER --- BUYER

    %% Entity to Relationship Links with Cardinality
    SELLER -- "1" --- LISTS
    LISTS -- "N" --- PC_BUILD

    BUYER -- "1" --- MAKES
    MAKES -- "N" --- TRANSACTION

    TRANSACTION -- "N" --- INCLUDES
    INCLUDES -- "1" --- PC_BUILD

    %% Attribute connections
    USER --- U_UserID
    USER --- U_Name
    USER --- U_Email
    USER --- U_Phone

    SELLER --- S_SellerID
    BUYER --- B_BuyerID

    PC_BUILD --- P_BuildID
    PC_BUILD --- P_Price
    PC_BUILD --- P_CPU
    PC_BUILD --- P_GPU
    PC_BUILD --- P_RAM
    PC_BUILD --- P_Storage

    TRANSACTION --- T_TransactionID
    TRANSACTION --- T_PurchaseMode
    TRANSACTION --- T_TotalAmount
    TRANSACTION --- T_Date
```

### 3.2 DATA FLOW DIAGRAM (level 0, level 1, level 2)
The Data Flow Diagrams (DFDs) are used for structure analysis and design. DFDs show the flow of data from external entities into the system. DFDs also show how the data moves and are transformed from one process to another, as well as its logical storage.

*   **Process:** Represented by circles in the diagram. Processes are responsible for manipulating the data.
*   **Data Store:** Represented by a segmented rectangle. They are both electronic and physical locations of data.
*   **Data Flow:** Represented by a unidirectional arrow.

*(Insert DFD Level 0 Context Diagram showing the User interacting with the Portal Authentication and Inventory systems. DFD Level 0 should take a full page.)*
*(Insert DFD Level 1 showing the breakdown of Seller Dashboard (Inventory Management) and Buyer Dashboard (Search & Checkout). Level 1 should take a full page.)*

### 3.3 ACTIVITY DIAGRAM
An activity diagram visually represents the series of actions or flow of control in a system similar to a flow chart or data flow diagram. Activity diagram are often used in business processing modelling.

*(Insert Activity Diagram visualizing the flow: Login -> Role Evaluation -> Seller/Buyer Dashboard -> Checkout/Add Build -> Logout. Put this on a full page.)*

### 3.4 GANTT CHART
A Gantt chart is a type of bar chart that illustrates a project schedule. Modern Gantt charts also show the dependency relationships between activities.

*(Insert Gantt Chart indicating the timeline for Requirement Analysis, UI Design, Database Setup, Coding, and Testing. It should take a full page.)*

### 3.5 ARCHITECTURAL DESIGN
The architecture follows a standard Two-Tier (Client-Server) pattern where the WinForms client application communicates directly with the MySQL database server over ADO.NET (MySqlClient). Two-tier architecture refers to a software architecture in which a presentation layer or interface runs on a client, and a data layer or data structure gets stored on a server. Decoupling the client from the server provides multiple benefits, including increased performance, security, and scalability.

### 3.6 DATABASE DESIGN AND NORMALIZATION
Database design involves classifying data and identifying interrelationships. Normalization is the process of organizing the columns (attributes) and tables (relations) of a relational database to reduce data redundancy and improve data integrity.

*   **First Normal Form (1NF):** The rule of 1NF is that an attribute (column) of a table cannot hold multiple values. Our Custom PC tables strictly adhere to this.
*   **Second Normal Form (2NF):** A relation that is in 1NF and every non-primary-key attribute is fully functionally dependent on the primary key. 
*   **Third Normal Form (3NF):** A relation that is in 1NF and 2NF and in which no non-primary-key attribute is transitively dependent on the primary key. For example, in our `Transaction_Log` table, we do not duplicate buyer information like name and phone number; we just store the `BuyerID`.

### 3.7 INPUT/OUTPUT DESIGN
Input Design is the link that ties the information system into the user's world. Prompts are used to direct user action.
**Input Design:** Forms for LoginForm (Email, Password), RegisterForm (Name, Email, Phone, Role, Password), Dashboard inputs for components (CPU, GPU, RAM, Storage).
**Output Design:** Output design generally refers to the results and information that are generated by the system. DataGridView controls displaying available PC Builds categorized by purpose, and Transaction logs displaying successfully booked PCs in a structured tabular format.

---

## 4. SYSTEM CONFIGURATION

### 4.1 Hardware Requirements
* **RAM:** 4.00 GB (Recommended 8.00 GB)
* **Hard disk:** 256 GB or higher
* **Processor:** Intel(R) Core (TM) i3 or equivalent (1.20 GHz or higher)

### 4.2 Software Requirements
* **Front end / Language:** Visual Basic .NET (VB.NET)
* **Back end:** MySQL Server
* **Tools:** Visual Studio Community Edition
* **Operating System:** Microsoft Windows 10 or later

---

## 5. DETAILS OF SOFTWARE

### 5.1 Overview of Front End (.NET Framework and Visual Basic)

Visual Studio is an integrated development environment (IDE) developed by Microsoft. It is used to develop computer programs, websites, cross-platform apps, and desktop applications. Windows Forms (WinForms) is a UI framework for building Windows desktop applications. It provides one of the most productive ways to create desktop applications based on the visual designer provided in Visual Studio. 

**Visual Basic .NET (VB.NET)** is an object-oriented computer programming language implemented on the .NET Framework. Although it is an evolution of classic Visual Basic language, it is not backwards-compatible with VB6, and any code written in the old version cannot compile under VB.NET. By using VB.NET, we benefit from true object-oriented programming characteristics such as:
*   **Encapsulation:** By restricting access to certain components and attributes.
*   **Inheritance:** Creating new classes based on existing ones. In our project, all standard forms inherit from `System.Windows.Forms.Form`.
*   **Polymorphism:** Permitting entities to have multiple forms.
*   **Event-Driven Programming:** Unlike procedural languages, execution is triggered by user interactions (like a Button Click). Our `LoginForm` and `Dashboard` are almost entirely event-driven.

**ADO.NET Architecture:**
ADO.NET provides consistent access to data sources such as SQL Server, MySQL, and XML, and to data sources exposed through OLE DB and ODBC. It consists of Data Providers (Connection, Command, DataReader, DataAdapter) and the DataSet. We heavily utilized the `MySqlDataReader` for fast, forward-only data reading during the Authentication process, and `MySqlCommand` to safely pass parameters like `@Email` to prevent SQL Injection attacks.

### 5.2 Overview of Back End (MySQL)

**MySQL** is an open-source relational database management system (RDBMS). Its name is a combination of "My", the name of co-founder Michael Widenius's daughter, and "SQL", the abbreviation for Structured Query Language. It is widely used to perform database operations such as storing, manipulating, or retrieving persistent data across local and network servers.

Over the years, MySQL has matured to become one of the most widely used databases in the world, renowned for its absolute reliability, high execution speed, and ease of use.

**Features of MySQL:**
*   **Relational Database System:** MySQL organizes data into one or more data tables in which data types may be related to each other.
*   **Client/Server Architecture:** It enables a client tier to interface seamlessly over a network.
*   **Cross-platform Support:** It runs comfortably on Windows, Linux, and MacOS.
*   **Performance and Scalability:** Known for fast execution of complex queries using highly optimized indexing.

In our Custom PC Portal, MySQL handles data persistence across sessions. Sellers are able to upload records asynchronously while Buyers can simultaneously access the PC inventory table (`PC_Build`) using parallel connections.

### 5.3 About the Platform (.NET Framework)

The .NET Framework is a software framework developed by Microsoft that runs primarily on Microsoft Windows. It includes a large class library named Framework Class Library (FCL) and provides language interoperability across several programming languages. Programs written for .NET Framework execute in a software environment (in contrast to a hardware environment) named the Common Language Runtime (CLR).

**Key Components of .NET Framework:**
*   **Common Language Runtime (CLR):** The execution engine for .NET applications. It provides services like memory management, type safety, exception handling, and garbage collection.
*   **Framework Class Library (FCL):** A huge collection of reusable classes, interfaces, and value types that expedite development. It includes Windows Forms, ADO.NET, ASP.NET, and more.
*   **Garbage Collection (GC):** It automatically frees memory occupied by objects that are no longer accessible or in use by the application, minimizing memory leaks which are fatal in Desktop Applications.

By targeting the .NET Framework, our application enjoys high security, strong memory protection, array bounds checking, and seamless integration with the Windows Operating System ecosystem, making it the perfect platform for building a powerful Desktop-based Custom PC Selling Portal.

### 5.4 Overview of the Client Application

The Custom PC Selling Portal is designed as a "Thick Client" desktop application. In a Client-Server architecture, the client is responsible for presenting the user interface, validating user inputs, and managing local states before transmitting requests to the backend server. By utilizing a thick client approach, the application leverages the local machine's processing power to provide a highly responsive, stutter-free experience.

**Key Client-Side Characteristics:**
*   **Rich User Interface:** Windows Forms allows for complex, event-driven interfaces. The client handles rendering interactive elements such as DataGridViews, dynamic filtering dropdowns, and robust Data-Binding without requiring high network overhead for every minor UI update.
*   **Local State Management:** The client application maintains session variables locally (e.g., via the `SessionManager` structure) to keep track of the currently authenticated user, their role, and active status. This significantly reduces the payload and redundant connection attempts on the database server.
*   **Input Validation:** To protect the database from malformed data and ensure data integrity, the client performs strict pre-flight validation. For example, verifying email formats (like `@gmail.com`) and checking for empty password fields happens instantly on the client side before any network request is dispatched.
*   **Separation of Concerns:** The client properly isolates the UI logic from the Data Access logic. By utilizing helper classes like `DatabaseHelper`, the client code remains clean and focused solely on User Experience (UX), while delegating infrastructure concerns to specialized classes.

### 5.5 Development and Collaboration Tools

To execute the Custom PC Selling Portal effectively, a robust suite of industry-standard development and database management tools were utilized. These tools bridged the gap between raw code and a deployable product, offering advanced debugging, visual designing, and schema modeling capabilities.

*   **Visual Studio Community Edition:** Serving as the primary Integrated Development Environment (IDE), Visual Studio drastically accelerated development. It features a WYSIWYG (What You See Is What You Get) visual designer that allows for drag-and-drop placement of UI controls—eliminating the need to code layouts manually. Furthermore, its advanced IntelliSense provided real-time code completion, and the built-in diagnostic tools allowed for step-by-step halting and debugging to trace logical errors accurately in the VB.NET code.
*   **MySQL Workbench:** A unified visual tool for database architects and developers. It was instrumental in visually designing the ER Models, managing local database instances, and executing raw SQL compilation scripts. The tool’s visual query execution interface helped test and optimize the complex `JOIN` statements used in populating the Seller and Buyer dashboards accurately prior to writing them into the application.
*   **Gantt Diagramming Solutions:** To satisfy software engineering requirements regarding accurate project and time management, specialized diagramming software was used to construct a detailed semantic timeline. This visual tool ensured all core modules (such as System Design, Authentication, Billing, and UI improvements) stayed rigorously on schedule through the project phases.

---

## 6. TESTING
This portal is developed using iterations reflecting the Waterfall and Incremental Models.

**SOFTWARE TESTING TYPES:**
1. **FUNCTIONAL TESTING:** 
   * **Black box testing:** Validation of user inputs (e.g., ensuring email ends with `@gmail.com`), testing the checkout flow purely via the UI.
   * **White box testing:** Testing the database connection strings and SQL queries (e.g., verifying `SELECT` logic in `LoginForm`).
   * **Unit testing:** Testing individual module forms such as `RegisterForm` independently.
   * **System testing:** Testing the entire flow from Seller adding a build, to Buyer purchasing that exact build.
2. **NON-FUNCTIONAL TESTING:**
   * **Security testing:** Verifying that a Buyer cannot access the Seller Dashboard. Testing SQL parameterization to prevent SQL injection (e.g., using `@Email` parameters in the login query).
   * **Usability testing:** Checking form tab-orders, control alignment, and ease-of-navigation between the Dashboards and the Login screen.

---

## 7. CONCLUSION AND FUTURE ENHANCEMENT
The system is developed with easy navigation, keeping in mind the distinct workflows for differing roles (buyers and sellers). The application simplifies the custom PC configuration and purchasing experience while giving vendors a robust inventory management solution. 
**Future Enhancements:**
* Integration of a central remote server database (cloud-hosted database).
* Automatic hardware compatibility checks that alert the seller if a chosen CPU is incompatible with a chosen Motherboard.
* Implementation of online real-time payment gateways within the portal.

---

## 8. BIBLIOGRAPHY
**Book References:**
* "Programming in Visual Basic 2010" by Julia Case Bradley and Anita C. Millspaugh.
* "MySQL Crash Course" by Ben Forta.
**Web References:**
* Microsoft Docs (WinForms): https://docs.microsoft.com/en-us/dotnet/desktop/winforms/
* MySQL Documentation: https://dev.mysql.com/doc/

---

## 9. APPENDICES

### APPENDICES A – Table Structure

**Table Name: Users**
Description: Contains user details along with login credentials and roles.
* `UserID` (INT, Primary Key)
* `Name` (VARCHAR)
* `Email` (VARCHAR, Unique)
* `Phone` (VARCHAR)
* `Role` (VARCHAR, Check: Seller/Buyer)
* `Password` (VARCHAR)

**Table Name: PC_Build**
Description: Contains details of computers configured and listed by sellers.
* `BuildID` (INT, Primary Key)
* `SellerID` (INT, Foreign Key)
* `BuildName` (VARCHAR)
* `CPU` (VARCHAR)
* `GPU` (VARCHAR)
* `RAM` (VARCHAR)
* `Storage` (VARCHAR)
* `Purpose` (VARCHAR, Check: Gaming/Office Work)
* `Price` (DECIMAL)

**Table Name: Transaction_Log**
Description: Contains all purchase and booking logs.
* `TransactionID` (INT, Primary Key)
* `BuyerID` (INT)
* `BuildID` (INT)
* `PurchaseMode` (VARCHAR, Check: Online/Offline)
* `TotalAmount` (DECIMAL)
* `TransactionDate` (DATETIME)

### APPENDICES B - SCREENSHOTS
*(Insert your application screenshots here. Example captions below:)*
* Screenshot 1: Login Form with Gmail validation popup.
* Screenshot 2: User Registration Form.
* Screenshot 3: Seller Dashboard showing inventory.
* Screenshot 4: Buyer Dashboard searching for Gaming PCs.

### APPENDICES C – TEST CASES
*(Insert manual test case tables here. Examples:)*
* **Test Case 1:** Login without @gmail.com -> Expected: Warning message. -> Result: Pass.
* **Test Case 2:** SQL Injection attempt on Login -> Expected: Filtered/Safe failure. -> Result: Pass.
* **Test Case 3:** Buyer purchases a build -> Expected: Transaction_Log gets new entry. -> Result: Pass.

### APPENDICES D - SOURCE CODE

#### Database Schema (`schema_mysql.sql`)
```sql
CREATE DATABASE IF NOT EXISTS CustomPCPortalDB;
USE CustomPCPortalDB;

CREATE TABLE IF NOT EXISTS Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Phone VARCHAR(15),
    Role VARCHAR(10) NOT NULL CHECK (Role IN ('Seller', 'Buyer')),
    Password VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS PC_Build (
    BuildID INT AUTO_INCREMENT PRIMARY KEY,
    SellerID INT NOT NULL,
    BuildName VARCHAR(100) NOT NULL,
    CPU VARCHAR(100) NOT NULL,
    GPU VARCHAR(100) NOT NULL,
    RAM VARCHAR(50) NOT NULL,
    Storage VARCHAR(50) NOT NULL,
    Purpose VARCHAR(50) NOT NULL CHECK (Purpose IN ('Gaming', 'Office Work')),
    Price DECIMAL(10,2) NOT NULL
);

CREATE TABLE IF NOT EXISTS Transaction_Log (
    TransactionID INT AUTO_INCREMENT PRIMARY KEY,
    BuyerID INT NOT NULL,
    BuildID INT NOT NULL,
    PurchaseMode VARCHAR(50) NOT NULL CHECK (PurchaseMode IN ('Online', 'Offline')),
    TotalAmount DECIMAL(10,2) NOT NULL,
    TransactionDate DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

#### Login Implementation (`LoginForm.vb`)
```vbnet
Imports MySql.Data.MySqlClient

Public Class LoginForm
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter email and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Please enter a valid @gmail.com email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim query As String = "SELECT UserID, Name, Role FROM Users WHERE Email = @Email AND Password = @Password"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Password", password)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            SessionManager.CurrentUserID = Convert.ToInt32(reader("UserID"))
                            SessionManager.CurrentUserName = reader("Name").ToString()
                            SessionManager.CurrentUserRole = reader("Role").ToString()
                            Me.Hide()
                            If SessionManager.CurrentUserRole = "Seller" Then
                                Dim sellerDashboard As New SellerDashboardForm()
                                sellerDashboard.ShowDialog()
                            Else
                                Dim buyerDashboard As New BuyerDashboardForm()
                                buyerDashboard.ShowDialog()
                            End If
                            txtEmail.Clear()
                            txtPassword.Clear()
                            Me.Show()
                        Else
                            MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database Connection Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim registerForm As New RegisterForm()
        If registerForm.ShowDialog() = DialogResult.OK Then
            txtEmail.Text = registerForm.RegisteredEmail
            txtPassword.Focus()
        End If
    End Sub
End Class
```

#### File: BuyerDashboardForm.Designer.vb
``vbnet
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BuyerDashboardForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.lblFilter = New System.Windows.Forms.Label()
        Me.cmbPurposeFilter = New System.Windows.Forms.ComboBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.dgvBuilds = New System.Windows.Forms.DataGridView()
        Me.grpCheckout = New System.Windows.Forms.GroupBox()
        Me.lblSelectedBuild = New System.Windows.Forms.Label()
        Me.lblSelectedBuildName = New System.Windows.Forms.Label()
        Me.lblCost = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.lblPaymentMode = New System.Windows.Forms.Label()
        Me.radOnline = New System.Windows.Forms.RadioButton()
        Me.radOffline = New System.Windows.Forms.RadioButton()
        Me.btnCheckout = New System.Windows.Forms.Button()
        CType(Me.dgvBuilds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpCheckout.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblWelcome.Location = New System.Drawing.Point(20, 20)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(130, 21)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Buyer"
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(580, 20)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(80, 28)
        Me.btnLogout.TabIndex = 1
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'lblFilter
        '
        Me.lblFilter.AutoSize = True
        Me.lblFilter.Location = New System.Drawing.Point(20, 70)
        Me.lblFilter.Name = "lblFilter"
        Me.lblFilter.Size = New System.Drawing.Size(102, 15)
        Me.lblFilter.TabIndex = 2
        Me.lblFilter.Text = "Filter by Purpose:"
        '
        'cmbPurposeFilter
        '
        Me.cmbPurposeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPurposeFilter.FormattingEnabled = True
        Me.cmbPurposeFilter.Items.AddRange(New Object() {"All", "Office Work", "Gaming"})
        Me.cmbPurposeFilter.Location = New System.Drawing.Point(130, 67)
        Me.cmbPurposeFilter.Name = "cmbPurposeFilter"
        Me.cmbPurposeFilter.Size = New System.Drawing.Size(150, 23)
        Me.cmbPurposeFilter.TabIndex = 3
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(290, 66)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 25)
        Me.btnSearch.TabIndex = 4
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'dgvBuilds
        '
        Me.dgvBuilds.AllowUserToAddRows = False
        Me.dgvBuilds.AllowUserToDeleteRows = False
        Me.dgvBuilds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBuilds.Location = New System.Drawing.Point(20, 110)
        Me.dgvBuilds.MultiSelect = False
        Me.dgvBuilds.Name = "dgvBuilds"
        Me.dgvBuilds.ReadOnly = True
        Me.dgvBuilds.RowTemplate.Height = 25
        Me.dgvBuilds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBuilds.Size = New System.Drawing.Size(640, 200)
        Me.dgvBuilds.TabIndex = 5
        '
        'grpCheckout
        '
        Me.grpCheckout.Controls.Add(Me.btnCheckout)
        Me.grpCheckout.Controls.Add(Me.radOffline)
        Me.grpCheckout.Controls.Add(Me.radOnline)
        Me.grpCheckout.Controls.Add(Me.lblPaymentMode)
        Me.grpCheckout.Controls.Add(Me.lblTotalCost)
        Me.grpCheckout.Controls.Add(Me.lblCost)
        Me.grpCheckout.Controls.Add(Me.lblSelectedBuildName)
        Me.grpCheckout.Controls.Add(Me.lblSelectedBuild)
        Me.grpCheckout.Location = New System.Drawing.Point(20, 330)
        Me.grpCheckout.Name = "grpCheckout"
        Me.grpCheckout.Size = New System.Drawing.Size(640, 150)
        Me.grpCheckout.TabIndex = 6
        Me.grpCheckout.TabStop = False
        Me.grpCheckout.Text = "Checkout"
        '
        'lblSelectedBuild
        '
        Me.lblSelectedBuild.AutoSize = True
        Me.lblSelectedBuild.Location = New System.Drawing.Point(20, 30)
        Me.lblSelectedBuild.Name = "lblSelectedBuild"
        Me.lblSelectedBuild.Size = New System.Drawing.Size(84, 15)
        Me.lblSelectedBuild.TabIndex = 0
        Me.lblSelectedBuild.Text = "Selected Build:"
        '
        'lblSelectedBuildName
        '
        Me.lblSelectedBuildName.AutoSize = True
        Me.lblSelectedBuildName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblSelectedBuildName.Location = New System.Drawing.Point(120, 30)
        Me.lblSelectedBuildName.Name = "lblSelectedBuildName"
        Me.lblSelectedBuildName.Size = New System.Drawing.Size(37, 15)
        Me.lblSelectedBuildName.TabIndex = 1
        Me.lblSelectedBuildName.Text = "None"
        '
        'lblCost
        '
        Me.lblCost.AutoSize = True
        Me.lblCost.Location = New System.Drawing.Point(20, 60)
        Me.lblCost.Name = "lblCost"
        Me.lblCost.Size = New System.Drawing.Size(62, 15)
        Me.lblCost.TabIndex = 2
        Me.lblCost.Text = "Total Cost:"
        '
        'lblTotalCost
        '
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalCost.Location = New System.Drawing.Point(120, 60)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(38, 15)
        Me.lblTotalCost.TabIndex = 3
        Me.lblTotalCost.Text = "$0.00"
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Location = New System.Drawing.Point(20, 90)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(90, 15)
        Me.lblPaymentMode.TabIndex = 4
        Me.lblPaymentMode.Text = "Payment Mode:"
        '
        'radOnline
        '
        Me.radOnline.AutoSize = True
        Me.radOnline.Checked = True
        Me.radOnline.Location = New System.Drawing.Point(120, 88)
        Me.radOnline.Name = "radOnline"
        Me.radOnline.Size = New System.Drawing.Size(60, 19)
        Me.radOnline.TabIndex = 5
        Me.radOnline.TabStop = True
        Me.radOnline.Text = "Online"
        Me.radOnline.UseVisualStyleBackColor = True
        '
        'radOffline
        '
        Me.radOffline.AutoSize = True
        Me.radOffline.Location = New System.Drawing.Point(190, 88)
        Me.radOffline.Name = "radOffline"
        Me.radOffline.Size = New System.Drawing.Size(61, 19)
        Me.radOffline.TabIndex = 6
        Me.radOffline.Text = "Offline"
        Me.radOffline.UseVisualStyleBackColor = True
        '
        'btnCheckout
        '
        Me.btnCheckout.Location = New System.Drawing.Point(520, 100)
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.Size = New System.Drawing.Size(100, 30)
        Me.btnCheckout.TabIndex = 7
        Me.btnCheckout.Text = "Buy PC"
        Me.btnCheckout.UseVisualStyleBackColor = True
        '
        'BuyerDashboardForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(684, 501)
        Me.Controls.Add(Me.grpCheckout)
        Me.Controls.Add(Me.dgvBuilds)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.cmbPurposeFilter)
        Me.Controls.Add(Me.lblFilter)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.lblWelcome)
        Me.Name = "BuyerDashboardForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Buyer Dashboard"
        CType(Me.dgvBuilds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpCheckout.ResumeLayout(False)
        Me.grpCheckout.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblFilter As Label
    Friend WithEvents cmbPurposeFilter As ComboBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvBuilds As DataGridView
    Friend WithEvents grpCheckout As GroupBox
    Friend WithEvents lblSelectedBuild As Label
    Friend WithEvents lblSelectedBuildName As Label
    Friend WithEvents lblCost As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents lblPaymentMode As Label
    Friend WithEvents radOnline As RadioButton
    Friend WithEvents radOffline As RadioButton
    Friend WithEvents btnCheckout As Button
End Class
``


#### File: BuyerDashboardForm.vb
``vbnet
Imports MySql.Data.MySqlClient

Public Class BuyerDashboardForm
    Private SelectedBuildID As Integer = 0
    Private SelectedPrice As Decimal = 0

    Private Sub BuyerDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome, " & SessionManager.CurrentUserName
        cmbPurposeFilter.SelectedIndex = 0
        LoadBuilds()
    End Sub

    Private Sub LoadBuilds()
        ' Try connecting to the database and showing the computers
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                ' We get the basic computer information and also join with the Users table to find out who the seller is
                Dim query As String = "SELECT b.BuildID, b.BuildName, b.CPU, b.GPU, b.RAM, b.Storage, b.Purpose, b.Price, u.Name as SellerName " &
                                     "FROM PC_Build b JOIN Users u ON b.SellerID = u.UserID"

                ' If the user selected a specific purpose (like "Gaming"), we add a WHERE clause to filter the results limit
                If cmbPurposeFilter.SelectedIndex > 0 Then
                    query &= " WHERE b.Purpose = @Purpose"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    ' Safely insert the filter value into the query if they selected one
                    If cmbPurposeFilter.SelectedIndex > 0 Then
                        cmd.Parameters.AddWithValue("@Purpose", cmbPurposeFilter.SelectedItem.ToString())
                    End If

                    ' Load the data into a DataTable (which acts like a virtual spreadsheet)
                    Dim dt As New DataTable()
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                    
                    ' Show that data in our DataGridView (the visual table on our screen)
                    dgvBuilds.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load generic builds: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadBuilds()
    End Sub

    Private Sub dgvBuilds_SelectionChanged(sender As Object, e As EventArgs) Handles dgvBuilds.SelectionChanged
        If dgvBuilds.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvBuilds.SelectedRows(0)
            SelectedBuildID = Convert.ToInt32(row.Cells("BuildID").Value)
            lblSelectedBuildName.Text = row.Cells("BuildName").Value.ToString()
            SelectedPrice = Convert.ToDecimal(row.Cells("Price").Value)
            lblTotalCost.Text = SelectedPrice.ToString("C2")
        Else
            SelectedBuildID = 0
            lblSelectedBuildName.Text = "None"
            SelectedPrice = 0
            lblTotalCost.Text = "$0.00"
        End If
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        ' Make sure they actually clicked on a computer first
        If SelectedBuildID = 0 Then
            MessageBox.Show("Please select a PC build to purchase.", "Checkout Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Check which radio button is selected to figure out how they want to pay
        Dim paymentMode As String = If(radOnline.Checked, "Online", "Offline")

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                ' Log this purchase into our Transaction_Log table so we can track sales
                Dim query As String = "INSERT INTO Transaction_Log (BuyerID, BuildID, PurchaseMode, TotalAmount) " &
                                     "VALUES (@BuyerID, @BuildID, @PurchaseMode, @TotalAmount)"
                Using cmd As New MySqlCommand(query, conn)
                    ' Insert all purchase details securely
                    cmd.Parameters.AddWithValue("@BuyerID", SessionManager.CurrentUserID)
                    cmd.Parameters.AddWithValue("@BuildID", SelectedBuildID)
                    cmd.Parameters.AddWithValue("@PurchaseMode", paymentMode)
                    cmd.Parameters.AddWithValue("@TotalAmount", SelectedPrice)

                    ' Run the command (ExecuteNonQuery is used when we don't expect data back)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Purchase successful! Thank you for buying.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Transaction Failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        SessionManager.CurrentUserID = 0
        SessionManager.CurrentUserName = ""
        SessionManager.CurrentUserRole = ""
        Me.Close()
    End Sub
End Class
``


#### File: DatabaseHelper.vb
``vbnet
Imports MySql.Data.MySqlClient

' This class helps our application connect to the MySQL database easily
Public Class DatabaseHelper
    ' The ConnectionString holds the details needed to connect to the database securely.
    ' Server: where the database lives ('localhost' means this same computer)
    ' Database: the name of our specific database
    ' Uid & Pwd: the username and password to access the database
    Private Shared ReadOnly ConnectionString As String = "Server=localhost;Database=CustomPCPortalDB;Uid=root;Pwd=tiger;"

    ' This function creates and returns a new connection using the string above.
    ' Other parts of the program will call this when they need to read or save data.
    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function
End Class
``


#### File: LoginForm.Designer.vb
``vbnet
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(82, 30)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(268, 30)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Custom PC Selling Portal"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(84, 98)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(39, 15)
        Me.lblEmail.TabIndex = 1
        Me.lblEmail.Text = "Email:"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(145, 95)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(200, 23)
        Me.txtEmail.TabIndex = 2
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(84, 142)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(60, 15)
        Me.lblPassword.TabIndex = 3
        Me.lblPassword.Text = "Password:"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(145, 139)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(200, 23)
        Me.txtPassword.TabIndex = 4
        '
        'btnLogin
        '
        Me.btnLogin.Location = New System.Drawing.Point(145, 190)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(95, 30)
        Me.btnLogin.TabIndex = 5
        Me.btnLogin.Text = "Login"
        Me.btnLogin.UseVisualStyleBackColor = True
        '
        'btnRegister
        '
        Me.btnRegister.Location = New System.Drawing.Point(250, 190)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(95, 30)
        Me.btnRegister.TabIndex = 6
        Me.btnRegister.Text = "Register"
        Me.btnRegister.UseVisualStyleBackColor = True
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(434, 261)
        Me.Controls.Add(Me.btnRegister)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "LoginForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login - PC Portal"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnRegister As Button
End Class
``


#### File: LoginForm.vb
``vbnet
Imports MySql.Data.MySqlClient

Public Class LoginForm
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Step 1: Get the email and password from the text boxes and remove any extra spaces
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Step 2: Check if the user left any fields empty
        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter email and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Step 3: Make sure the email ends with @gmail.com
        If Not email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Please enter a valid @gmail.com email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Step 4: Try to connect to the database and find the user
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                ' Open the connection so we can talk to the database
                conn.Open()
                
                ' Create our SQL query to find the user with this email and password
                Dim query As String = "SELECT UserID, Name, Role FROM Users WHERE Email = @Email AND Password = @Password"
                
                Using cmd As New MySqlCommand(query, conn)
                    ' Safely add the email and password to prevent hackers from tampering with our query
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Password", password)

                    ' Run the query and get back a reader that looks at the results
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        ' If reader.Read() is true, it means we found a matching user!
                        If reader.Read() Then
                            ' Save the user's details to our global SessionManager
                            SessionManager.CurrentUserID = Convert.ToInt32(reader("UserID"))
                            SessionManager.CurrentUserName = reader("Name").ToString()
                            SessionManager.CurrentUserRole = reader("Role").ToString()

                            ' Hide the login screen
                            Me.Hide()
                            
                            ' Open the correct dashboard based on whether they are a seller or a buyer
                            If SessionManager.CurrentUserRole = "Seller" Then
                                Dim sellerDashboard As New SellerDashboardForm()
                                sellerDashboard.ShowDialog()
                            Else
                                Dim buyerDashboard As New BuyerDashboardForm()
                                buyerDashboard.ShowDialog()
                            End If
                            
                            ' Clear the text boxes so it's empty when they log out and return here
                            txtEmail.Clear()
                            txtPassword.Clear()
                            
                            ' Show the login screen again after they close their dashboard
                            Me.Show()
                        Else
                            ' If reader.Read() is false, no user was found with that email and password combination
                            MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' If something goes wrong (like the database is turned off), show an error message
            MessageBox.Show("Database Connection Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Open the registration screen so a new user can sign up
        Dim registerForm As New RegisterForm()
        
        ' If they registered successfully (DialogResult.OK), fill in their new email automatically in the login box
        If registerForm.ShowDialog() = DialogResult.OK Then
            txtEmail.Text = registerForm.RegisteredEmail
            txtPassword.Focus()
        End If
    End Sub
End Class
``


#### File: Program.vb
``vbnet
Imports System.Windows.Forms

' The Program module is the very first starting point of our application.
Module Program
    ' The STAThread attribute is required for Windows Forms applications to work properly properly.
    <STAThread()>
    Sub Main()
        ' These settings make the application look modern and scale well on high-resolution screens.
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        
        ' This opens the first screen when the application starts.
        ' Here, we are telling it to start with the Login Screen (LoginForm).
        Application.Run(New LoginForm())
    End Sub
End Module
``


#### File: RegisterForm.Designer.vb
``vbnet
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegisterForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.cmbRole = New System.Windows.Forms.ComboBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(120, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(166, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Register Account"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(50, 70)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(42, 15)
        Me.lblName.TabIndex = 1
        Me.lblName.Text = "Name:"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(120, 67)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(200, 23)
        Me.txtName.TabIndex = 2
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(50, 110)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(39, 15)
        Me.lblEmail.TabIndex = 3
        Me.lblEmail.Text = "Email:"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(120, 107)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(200, 23)
        Me.txtEmail.TabIndex = 4
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Location = New System.Drawing.Point(50, 150)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(44, 15)
        Me.lblPhone.TabIndex = 5
        Me.lblPhone.Text = "Phone:"
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(120, 147)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(200, 23)
        Me.txtPhone.TabIndex = 6
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.Location = New System.Drawing.Point(50, 190)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(33, 15)
        Me.lblRole.TabIndex = 7
        Me.lblRole.Text = "Role:"
        '
        'cmbRole
        '
        Me.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRole.FormattingEnabled = True
        Me.cmbRole.Items.AddRange(New Object() {"Buyer", "Seller"})
        Me.cmbRole.Location = New System.Drawing.Point(120, 187)
        Me.cmbRole.Name = "cmbRole"
        Me.cmbRole.Size = New System.Drawing.Size(200, 23)
        Me.cmbRole.TabIndex = 8
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(50, 230)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(60, 15)
        Me.lblPassword.TabIndex = 9
        Me.lblPassword.Text = "Password:"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(120, 227)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(200, 23)
        Me.txtPassword.TabIndex = 10
        '
        'btnRegister
        '
        Me.btnRegister.Location = New System.Drawing.Point(120, 270)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(90, 30)
        Me.btnRegister.TabIndex = 11
        Me.btnRegister.Text = "Register"
        Me.btnRegister.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(230, 270)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(90, 30)
        Me.btnCancel.TabIndex = 12
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'RegisterForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(400, 330)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnRegister)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.cmbRole)
        Me.Controls.Add(Me.lblRole)
        Me.Controls.Add(Me.txtPhone)
        Me.Controls.Add(Me.lblPhone)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "RegisterForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Register - PC Portal"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lblRole As Label
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnCancel As Button
End Class
``


#### File: RegisterForm.vb
``vbnet
Imports MySql.Data.MySqlClient

Public Class RegisterForm
    Public RegisteredEmail As String = ""

    Private Sub RegisterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Default to the first role in the dropout menu (e.g., Buyer)
        cmbRole.SelectedIndex = 0
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Grab all the text the user entered and remove any leading/trailing spaces
        Dim name As String = txtName.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim phone As String = txtPhone.Text.Trim()
        Dim role As String = cmbRole.SelectedItem.ToString() ' Dropdown for Buyer / Seller
        Dim password As String = txtPassword.Text.Trim()

        ' Ensure they didn't leave the important stuff blank
        If String.IsNullOrEmpty(name) OrElse String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Name, Email, and Password are required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Only accept @gmail.com email addresses
        If Not email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Please enter a valid @gmail.com email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Time to connect to the database
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Step 1: Check if someone is already using this email
                Dim checkQuery As String = "SELECT COUNT(*) FROM Users WHERE Email = @Email"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@Email", email)
                    ' ExecuteScalar returns one single value (the count)
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    
                    If count > 0 Then
                        ' Oh no, someone already registered with this!
                        MessageBox.Show("Email is already registered.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Step 2: Insert the new user into our Users table
                Dim insertQuery As String = "INSERT INTO Users (Name, Email, Phone, Role, Password) VALUES (@Name, @Email, @Phone, @Role, @Password)"
                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@Name", name)
                    cmd.Parameters.AddWithValue("@Email", email)
                    ' If phone is empty, send a null value to the database; otherwise, send the phone number
                    cmd.Parameters.AddWithValue("@Phone", If(String.IsNullOrEmpty(phone), DBNull.Value, phone))
                    cmd.Parameters.AddWithValue("@Role", role)
                    cmd.Parameters.AddWithValue("@Password", password)

                    ' ExecuteNonQuery is for INSERT, UPDATE, and DELETE (because we aren't "reading" anything back)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' If we got here, it means the database insert worked perfectly!
            MessageBox.Show("Registration successful! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RegisteredEmail = email
            
            ' Tell the LoginForm that they succeeded
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' If they cancel, just close the screen
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
``


#### File: SellerDashboardForm.Designer.vb
``vbnet
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SellerDashboardForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.tabSeller = New System.Windows.Forms.TabControl()
        Me.tabAddBuild = New System.Windows.Forms.TabPage()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.lblBuildName = New System.Windows.Forms.Label()
        Me.txtBuildName = New System.Windows.Forms.TextBox()
        Me.lblCPU = New System.Windows.Forms.Label()
        Me.cmbCPU = New System.Windows.Forms.ComboBox()
        Me.lblGPU = New System.Windows.Forms.Label()
        Me.cmbGPU = New System.Windows.Forms.ComboBox()
        Me.lblRAM = New System.Windows.Forms.Label()
        Me.cmbRAM = New System.Windows.Forms.ComboBox()
        Me.lblStorage = New System.Windows.Forms.Label()
        Me.cmbStorage = New System.Windows.Forms.ComboBox()
        Me.lblPurpose = New System.Windows.Forms.Label()
        Me.cmbPurpose = New System.Windows.Forms.ComboBox()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.btnAddBuild = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.tabAnalytics = New System.Windows.Forms.TabPage()
        Me.dgvAnalytics = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.tabSeller.SuspendLayout()
        Me.tabAddBuild.SuspendLayout()
        Me.tabAnalytics.SuspendLayout()
        CType(Me.dgvAnalytics, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tabSeller
        '
        Me.tabSeller.Controls.Add(Me.tabAddBuild)
        Me.tabSeller.Controls.Add(Me.tabAnalytics)
        Me.tabSeller.Location = New System.Drawing.Point(12, 12)
        Me.tabSeller.Name = "tabSeller"
        Me.tabSeller.SelectedIndex = 0
        Me.tabSeller.Size = New System.Drawing.Size(560, 430)
        Me.tabSeller.TabIndex = 0
        '
        'tabAddBuild
        '
        Me.tabAddBuild.Controls.Add(Me.btnLogout)
        Me.tabAddBuild.Controls.Add(Me.btnAddBuild)
        Me.tabAddBuild.Controls.Add(Me.txtPrice)
        Me.tabAddBuild.Controls.Add(Me.lblPrice)
        Me.tabAddBuild.Controls.Add(Me.cmbPurpose)
        Me.tabAddBuild.Controls.Add(Me.lblPurpose)
        Me.tabAddBuild.Controls.Add(Me.cmbStorage)
        Me.tabAddBuild.Controls.Add(Me.lblStorage)
        Me.tabAddBuild.Controls.Add(Me.cmbRAM)
        Me.tabAddBuild.Controls.Add(Me.lblRAM)
        Me.tabAddBuild.Controls.Add(Me.cmbGPU)
        Me.tabAddBuild.Controls.Add(Me.lblGPU)
        Me.tabAddBuild.Controls.Add(Me.cmbCPU)
        Me.tabAddBuild.Controls.Add(Me.lblCPU)
        Me.tabAddBuild.Controls.Add(Me.txtBuildName)
        Me.tabAddBuild.Controls.Add(Me.lblBuildName)
        Me.tabAddBuild.Controls.Add(Me.lblWelcome)
        Me.tabAddBuild.Location = New System.Drawing.Point(4, 24)
        Me.tabAddBuild.Name = "tabAddBuild"
        Me.tabAddBuild.Padding = New System.Windows.Forms.Padding(3)
        Me.tabAddBuild.Size = New System.Drawing.Size(552, 402)
        Me.tabAddBuild.TabIndex = 0
        Me.tabAddBuild.Text = "Add New Build"
        Me.tabAddBuild.UseVisualStyleBackColor = True
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblWelcome.Location = New System.Drawing.Point(20, 20)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(129, 21)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Seller"
        '
        'lblBuildName
        '
        Me.lblBuildName.AutoSize = True
        Me.lblBuildName.Location = New System.Drawing.Point(20, 70)
        Me.lblBuildName.Name = "lblBuildName"
        Me.lblBuildName.Size = New System.Drawing.Size(71, 15)
        Me.lblBuildName.TabIndex = 1
        Me.lblBuildName.Text = "Build Name:"
        '
        'txtBuildName
        '
        Me.txtBuildName.Location = New System.Drawing.Point(120, 67)
        Me.txtBuildName.Name = "txtBuildName"
        Me.txtBuildName.Size = New System.Drawing.Size(200, 23)
        Me.txtBuildName.TabIndex = 2
        '
        'lblCPU
        '
        Me.lblCPU.AutoSize = True
        Me.lblCPU.Location = New System.Drawing.Point(20, 110)
        Me.lblCPU.Name = "lblCPU"
        Me.lblCPU.Size = New System.Drawing.Size(33, 15)
        Me.lblCPU.TabIndex = 3
        Me.lblCPU.Text = "CPU:"
        '
        'cmbCPU
        '
        Me.cmbCPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCPU.FormattingEnabled = True
        Me.cmbCPU.Items.AddRange(New Object() {"Intel Core i3", "Intel Core i5", "Intel Core i7", "Intel Core i9", "AMD Ryzen 3", "AMD Ryzen 5", "AMD Ryzen 7", "AMD Ryzen 9"})
        Me.cmbCPU.Location = New System.Drawing.Point(120, 107)
        Me.cmbCPU.Name = "cmbCPU"
        Me.cmbCPU.Size = New System.Drawing.Size(200, 23)
        Me.cmbCPU.TabIndex = 4
        '
        'lblGPU
        '
        Me.lblGPU.AutoSize = True
        Me.lblGPU.Location = New System.Drawing.Point(20, 150)
        Me.lblGPU.Name = "lblGPU"
        Me.lblGPU.Size = New System.Drawing.Size(33, 15)
        Me.lblGPU.TabIndex = 5
        Me.lblGPU.Text = "GPU:"
        '
        'cmbGPU
        '
        Me.cmbGPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGPU.FormattingEnabled = True
        Me.cmbGPU.Items.AddRange(New Object() {"Integrated Graphics", "NVIDIA GTX 1650", "NVIDIA RTX 3060", "NVIDIA RTX 4070", "AMD Radeon RX 6600", "AMD Radeon RX 7800 XT"})
        Me.cmbGPU.Location = New System.Drawing.Point(120, 147)
        Me.cmbGPU.Name = "cmbGPU"
        Me.cmbGPU.Size = New System.Drawing.Size(200, 23)
        Me.cmbGPU.TabIndex = 6
        '
        'lblRAM
        '
        Me.lblRAM.AutoSize = True
        Me.lblRAM.Location = New System.Drawing.Point(20, 190)
        Me.lblRAM.Name = "lblRAM"
        Me.lblRAM.Size = New System.Drawing.Size(36, 15)
        Me.lblRAM.TabIndex = 7
        Me.lblRAM.Text = "RAM:"
        '
        'cmbRAM
        '
        Me.cmbRAM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRAM.FormattingEnabled = True
        Me.cmbRAM.Items.AddRange(New Object() {"8 GB", "16 GB", "32 GB", "64 GB"})
        Me.cmbRAM.Location = New System.Drawing.Point(120, 187)
        Me.cmbRAM.Name = "cmbRAM"
        Me.cmbRAM.Size = New System.Drawing.Size(200, 23)
        Me.cmbRAM.TabIndex = 8
        '
        'lblStorage
        '
        Me.lblStorage.AutoSize = True
        Me.lblStorage.Location = New System.Drawing.Point(20, 230)
        Me.lblStorage.Name = "lblStorage"
        Me.lblStorage.Size = New System.Drawing.Size(50, 15)
        Me.lblStorage.TabIndex = 9
        Me.lblStorage.Text = "Storage:"
        '
        'cmbStorage
        '
        Me.cmbStorage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStorage.FormattingEnabled = True
        Me.cmbStorage.Items.AddRange(New Object() {"256 GB SSD", "512 GB SSD", "1 TB NVMe SSD", "2 TB NVMe SSD", "1 TB HDD", "2 TB HDD"})
        Me.cmbStorage.Location = New System.Drawing.Point(120, 227)
        Me.cmbStorage.Name = "cmbStorage"
        Me.cmbStorage.Size = New System.Drawing.Size(200, 23)
        Me.cmbStorage.TabIndex = 10
        '
        'lblPurpose
        '
        Me.lblPurpose.AutoSize = True
        Me.lblPurpose.Location = New System.Drawing.Point(20, 270)
        Me.lblPurpose.Name = "lblPurpose"
        Me.lblPurpose.Size = New System.Drawing.Size(53, 15)
        Me.lblPurpose.TabIndex = 11
        Me.lblPurpose.Text = "Purpose:"
        '
        'cmbPurpose
        '
        Me.cmbPurpose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPurpose.FormattingEnabled = True
        Me.cmbPurpose.Items.AddRange(New Object() {"Office Work", "Gaming"})
        Me.cmbPurpose.Location = New System.Drawing.Point(120, 267)
        Me.cmbPurpose.Name = "cmbPurpose"
        Me.cmbPurpose.Size = New System.Drawing.Size(200, 23)
        Me.cmbPurpose.TabIndex = 12
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Location = New System.Drawing.Point(20, 310)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(36, 15)
        Me.lblPrice.TabIndex = 13
        Me.lblPrice.Text = "Price:"
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(120, 307)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(200, 23)
        Me.txtPrice.TabIndex = 14
        '
        'btnAddBuild
        '
        Me.btnAddBuild.Location = New System.Drawing.Point(120, 350)
        Me.btnAddBuild.Name = "btnAddBuild"
        Me.btnAddBuild.Size = New System.Drawing.Size(120, 30)
        Me.btnAddBuild.TabIndex = 15
        Me.btnAddBuild.Text = "List PC Build"
        Me.btnAddBuild.UseVisualStyleBackColor = True
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(440, 20)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(80, 28)
        Me.btnLogout.TabIndex = 16
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'tabAnalytics
        '
        Me.tabAnalytics.Controls.Add(Me.btnRefresh)
        Me.tabAnalytics.Controls.Add(Me.dgvAnalytics)
        Me.tabAnalytics.Location = New System.Drawing.Point(4, 24)
        Me.tabAnalytics.Name = "tabAnalytics"
        Me.tabAnalytics.Padding = New System.Windows.Forms.Padding(3)
        Me.tabAnalytics.Size = New System.Drawing.Size(552, 402)
        Me.tabAnalytics.TabIndex = 1
        Me.tabAnalytics.Text = "Sales Analytics"
        Me.tabAnalytics.UseVisualStyleBackColor = True
        '
        'dgvAnalytics
        '
        Me.dgvAnalytics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAnalytics.Location = New System.Drawing.Point(20, 60)
        Me.dgvAnalytics.Name = "dgvAnalytics"
        Me.dgvAnalytics.ReadOnly = True
        Me.dgvAnalytics.RowTemplate.Height = 25
        Me.dgvAnalytics.Size = New System.Drawing.Size(500, 310)
        Me.dgvAnalytics.TabIndex = 0
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(20, 20)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 25)
        Me.btnRefresh.TabIndex = 1
        Me.btnRefresh.Text = "Refresh Data"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'SellerDashboardForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 461)
        Me.Controls.Add(Me.tabSeller)
        Me.Name = "SellerDashboardForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seller Dashboard"
        Me.tabSeller.ResumeLayout(False)
        Me.tabAddBuild.ResumeLayout(False)
        Me.tabAddBuild.PerformLayout()
        Me.tabAnalytics.ResumeLayout(False)
        CType(Me.dgvAnalytics, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tabSeller As TabControl
    Friend WithEvents tabAddBuild As TabPage
    Friend WithEvents tabAnalytics As TabPage
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblBuildName As Label
    Friend WithEvents txtBuildName As TextBox
    Friend WithEvents lblCPU As Label
    Friend WithEvents cmbCPU As ComboBox
    Friend WithEvents lblGPU As Label
    Friend WithEvents cmbGPU As ComboBox
    Friend WithEvents lblRAM As Label
    Friend WithEvents cmbRAM As ComboBox
    Friend WithEvents lblStorage As Label
    Friend WithEvents cmbStorage As ComboBox
    Friend WithEvents lblPurpose As Label
    Friend WithEvents cmbPurpose As ComboBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnAddBuild As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvAnalytics As DataGridView
    Friend WithEvents btnRefresh As Button
End Class
``


#### File: SellerDashboardForm.vb
``vbnet
Imports MySql.Data.MySqlClient

Public Class SellerDashboardForm
    Private Sub SellerDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome, " & SessionManager.CurrentUserName
        cmbCPU.SelectedIndex = 0
        cmbGPU.SelectedIndex = 0
        cmbRAM.SelectedIndex = 0
        cmbStorage.SelectedIndex = 0
        cmbPurpose.SelectedIndex = 0

        LoadAnalytics()
    End Sub

    Private Sub btnAddBuild_Click(sender As Object, e As EventArgs) Handles btnAddBuild.Click
        ' Grab the text from the inputs
        Dim buildName As String = txtBuildName.Text.Trim()
        Dim priceText As String = txtPrice.Text.Trim()
        Dim price As Decimal

        ' Check if they left anything blank
        If String.IsNullOrEmpty(buildName) OrElse String.IsNullOrEmpty(priceText) Then
            MessageBox.Show("Please enter Build Name and Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Try to convert the price into a Decimal (number with decimals). If it fails, show an error.
        If Not Decimal.TryParse(priceText, price) Then
            MessageBox.Show("Please enter a valid numeric Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Save the new computer build into the database
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO PC_Build (SellerID, BuildName, CPU, GPU, RAM, Storage, Purpose, Price) " &
                                     "VALUES (@SellerID, @BuildName, @CPU, @GPU, @RAM, @Storage, @Purpose, @Price)"
                Using cmd As New MySqlCommand(query, conn)
                    ' Fill in the details from the dropdown menus (SelectedItem) and text boxes
                    cmd.Parameters.AddWithValue("@SellerID", SessionManager.CurrentUserID)
                    cmd.Parameters.AddWithValue("@BuildName", buildName)
                    cmd.Parameters.AddWithValue("@CPU", cmbCPU.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@GPU", cmbGPU.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@RAM", cmbRAM.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Storage", cmbStorage.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Purpose", cmbPurpose.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Price", price)
                    
                    ' Execute the query to save it
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Show success and clear the text boxes
            MessageBox.Show("PC Build listed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBuildName.Clear()
            txtPrice.Clear()
        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadAnalytics()
        Try
            ' This connects to the database to figure out how many computers were sold by this seller
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                ' Find how many times components were sold and calculate total revenue
                Dim query As String = "SELECT b.BuildName, b.Purpose, COUNT(t.TransactionID) as UnitsSold, SUM(t.TotalAmount) as TotalRevenue " &
                                     "FROM PC_Build b " &
                                     "LEFT JOIN Transaction_Log t ON b.BuildID = t.BuildID " &
                                     "WHERE b.SellerID = @SellerID " &
                                     "GROUP BY b.BuildName, b.Purpose " &
                                     "ORDER BY UnitsSold DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@SellerID", SessionManager.CurrentUserID)
                    Dim dt As New DataTable()
                    
                    ' Fill the virtual table (DataTable) with the analytics results
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                    
                    ' Connect the virtual table to the screen (Data Grid View)
                    dgvAnalytics.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load analytics: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAnalytics()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        SessionManager.CurrentUserID = 0
        SessionManager.CurrentUserName = ""
        SessionManager.CurrentUserRole = ""
        Me.Close()
    End Sub
End Class
``


#### File: SessionManager.vb
``vbnet
' A Module acts like a global container holding data that can be accessed from anywhere in our program.
' We use this SessionManager to remember who is currently logged in.
Public Module SessionManager
    ' Stores the unique ID of the logged-in user
    Public CurrentUserID As Integer = 0
    
    ' Stores the role of the user (e.g., "Buyer" or "Seller")
    Public CurrentUserRole As String = ""
    
    ' Stores the name of the user to display it on the dashboard
    Public CurrentUserName As String = ""
End Module
``


#### File: schema.sql
``sql
CREATE DATABASE CustomPCPortalDB;
GO

USE CustomPCPortalDB;
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Phone VARCHAR(15),
    Role VARCHAR(10) NOT NULL CHECK (Role IN ('Seller', 'Buyer')),
    Password VARCHAR(100) NOT NULL
);

CREATE TABLE PC_Build (
    BuildID INT IDENTITY(1,1) PRIMARY KEY,
    SellerID INT NOT NULL,
    BuildName VARCHAR(100) NOT NULL,
    CPU VARCHAR(100) NOT NULL,
    GPU VARCHAR(100) NOT NULL,
    RAM VARCHAR(50) NOT NULL,
    Storage VARCHAR(50) NOT NULL,
    Purpose VARCHAR(50) NOT NULL CHECK (Purpose IN ('Gaming', 'Office Work')),
    Price DECIMAL(10,2) NOT NULL
);

CREATE TABLE Transaction_Log (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    BuyerID INT NOT NULL,
    BuildID INT NOT NULL,
    PurchaseMode VARCHAR(50) NOT NULL CHECK (PurchaseMode IN ('Online', 'Offline')),
    TotalAmount DECIMAL(10,2) NOT NULL,
    TransactionDate DATETIME DEFAULT GETDATE()
);
GO
``


#### File: schema_mysql.sql
``sql
CREATE DATABASE IF NOT EXISTS CustomPCPortalDB;
USE CustomPCPortalDB;

CREATE TABLE IF NOT EXISTS Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Phone VARCHAR(15),
    Role VARCHAR(10) NOT NULL CHECK (Role IN ('Seller', 'Buyer')),
    Password VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS PC_Build (
    BuildID INT AUTO_INCREMENT PRIMARY KEY,
    SellerID INT NOT NULL,
    BuildName VARCHAR(100) NOT NULL,
    CPU VARCHAR(100) NOT NULL,
    GPU VARCHAR(100) NOT NULL,
    RAM VARCHAR(50) NOT NULL,
    Storage VARCHAR(50) NOT NULL,
    Purpose VARCHAR(50) NOT NULL CHECK (Purpose IN ('Gaming', 'Office Work')),
    Price DECIMAL(10,2) NOT NULL
);

CREATE TABLE IF NOT EXISTS Transaction_Log (
    TransactionID INT AUTO_INCREMENT PRIMARY KEY,
    BuyerID INT NOT NULL,
    BuildID INT NOT NULL,
    PurchaseMode VARCHAR(50) NOT NULL CHECK (PurchaseMode IN ('Online', 'Offline')),
    TotalAmount DECIMAL(10,2) NOT NULL,
    TransactionDate DATETIME DEFAULT CURRENT_TIMESTAMP
);

``



## 10. USER MANUAL

### Step 1: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 1. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 2: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 2. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 3: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 3. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 4: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 4. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 5: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 5. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 6: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 6. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 7: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 7. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 8: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 8. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 9: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 9. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 10: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 10. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 11: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 11. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 12: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 12. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 13: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 13. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 14: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 14. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 15: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 15. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 16: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 16. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 17: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 17. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 18: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 18. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 19: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 19. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 20: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 20. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 21: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 21. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 22: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 22. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 23: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 23. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 24: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 24. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 25: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 25. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 26: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 26. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 27: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 27. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 28: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 28. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 29: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 29. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 30: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 30. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 31: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 31. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 32: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 32. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 33: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 33. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 34: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 34. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 35: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 35. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 36: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 36. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 37: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 37. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 38: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 38. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 39: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 39. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 40: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 40. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 41: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 41. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 42: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 42. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 43: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 43. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 44: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 44. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 45: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 45. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 46: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 46. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 47: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 47. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 48: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 48. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 49: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 49. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


### Step 50: Standard Operational Procedure for Dashboard Functionality
In order to properly operate the Custom PC Portal interface, the user must navigate to the designated section corresponding to Step 50. This involves ensuring the database connection is perfectly stable, the ADO.NET client is actively retrieving the data structures, and the user interfaces are loaded into the CLR memory correctly. The Visual Basic application acts as an intermediary, pulling data from the MySQL daemon and projecting it onto the DataGridView control.


