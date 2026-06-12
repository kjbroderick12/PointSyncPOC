# 📊 TaskTrackerPOC

A proof-of-concept ASP.NET Core MVC application that syncs completed Azure DevOps work items into a local database and displays them in a dashboard.

---

## 🚀 Features

- Email-based login (POC authentication)
- Azure DevOps work item synchronization
- Monthly dashboard view
- Background sync runs daily at 3:00 AM Pacific Time
- Duplicate prevention for work items
- Session-based user tracking
- Manual work item entry (user-created work items stored alongside Azure sync data)

---

## 🧰 Tech Stack

- ASP.NET Core MVC
- Entity Framework Core (Code First)
- MySQL
- Azure DevOps REST API
- Hosted Background Services

---

## ⚙️ Setup Instructions

### 1. Clone the repository

git clone <your-repo-url>  
cd PointSyncPOC  

---

### 2. Enable User Secrets

dotnet user-secrets init  

---

### 3. Configure secrets

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_DB_CONNECTION_STRING"  
dotnet user-secrets set "AzureDevOps:Pat" "YOUR_PAT"  
dotnet user-secrets set "AzureDevOps:Org" "YOUR_ORG"  
dotnet user-secrets set "AzureDevOps:Project" "YOUR_PROJECT"  

---

4. Run the application
dotnet run

The application will automatically apply any pending Entity Framework Core migrations on startup.

Note: A valid MySQL database must exist and be accessible through the configured connection string. Any pending migrations are applied automatically when the application starts.

---

### 5. Run the application

dotnet run  

Then open:
https://localhost:xxxx

---

## 🔄 How It Works

### Login Flow
- User enters email
- User is created if it does not exist
- Azure DevOps sync runs immediately
- Dashboard loads data from database

### Dashboard
- Shows current month work items
- Displays points and completion dates

### Background Sync
- Runs daily at 3:00 AM Pacific Time
- Syncs all users
- Updates database with new work items

---

## ⚠️ Limitations

- POC authentication (email only)
- No roles or permissions
- Azure DevOps API dependency
- Background service runs only while app is running
- No retry/resiliency for API failures

---

## 🚀 Future Improvements

- Admin dashboard for manual sync triggers
- Real-time dashboard updates (SignalR)
- Improved incremental sync strategy
- Retry logic for Azure DevOps failures
- OAuth integration with Azure DevOps
- Better logging and monitoring

---

## 👤 Author

Built as a learning proof-of-concept focused on:

- Azure DevOps integration
- ASP.NET Core background services
- Data synchronization patterns
- MVC architecture and service design
- External API integration
