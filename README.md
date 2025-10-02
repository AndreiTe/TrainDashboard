# TrainDashboard (ASP.NET Core 7) - Sample Project

## Quick start

Requirements:
- .NET 7 SDK
- MariaDB (or MySQL) running
- `task-m.json` included in Data/ (already copied)

Steps:

1. Create database and user (example):
   ```sql
   CREATE DATABASE train_dashboard CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   CREATE USER 'train_user'@'localhost' IDENTIFIED BY 'StrongPassword123!';
   GRANT ALL PRIVILEGES ON train_dashboard.* TO 'train_user'@'localhost';
   FLUSH PRIVILEGES;
   ```

2. (Optional) adjust `appsettings.json` connection string.

3. From project folder:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet restore
   dotnet ef migrations add Init
   dotnet ef database update
   dotnet run
   ```

4. Open `https://localhost:5001/` or `http://localhost:5000/`

API endpoints:
- `GET /api/simulate/next` - returns next simulated train entry (cycles through Data/task-m.json)
- `POST /api/incidents` - create incident (JSON body)
- `GET /api/incidents/byTrain/{trainNumber}` - fetch incidents for train

Notes:
- The project uses Pomelo.EntityFrameworkCore.MySql provider for MariaDB.
- If you prefer not to run EF migrations, you can create the `Incidents` table using the SQL in the original instructions.

