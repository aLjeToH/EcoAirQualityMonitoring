# Eco Air Quality Monitoring System

A desktop application for monitoring air quality data collected by a network of monitoring stations. It stores station measurements in PostgreSQL, compares them with reference (optimal) values and builds printable reports. Built with WPF on .NET Framework 4.7.2 using Npgsql and RDLC reports.

## Features

- **Login with database roles.** Users sign in with their PostgreSQL credentials. The `postgres` user gets the full admin window. Other users get a restricted window, so access is controlled by PostgreSQL roles and privileges.
- **Tables.** Browse stations with coordinates, measurement results, optimal values, servers, MQTT messages received from the stations, and users' favourite stations.
- **Reports** (RDLC, print layout):
  - list of stations with their city and address;
  - measured parameters with units and optimal (minimum/maximum) values;
  - maximum, minimum and average value of every parameter at a chosen station over a date range;
  - maximum PM2.5 and PM10 values per city over a date range;
  - number of measurements per air-quality category at a station, where the categories are derived from the optimal-value ranges and only poor categories are counted;
  - counts of sulfur dioxide and carbon monoxide measurements by category.

## Tech stack

| Layer | Technology |
|---|---|
| UI | WPF (.NET Framework 4.7.2) |
| Database | PostgreSQL: tables, views and aggregate queries |
| Data access | Npgsql 7, ADO.NET `DataSet` |
| Reports | Microsoft ReportViewer (RDLC) hosted in WPF |

### Data model

| Table / view | Purpose |
|---|---|
| `Station` | Monitoring stations: name, city, address |
| `Measured_Unit` | Measured parameters (PM2.5, PM10, SO₂, CO, ...) and their units |
| `Results` | Measurements: station, parameter, timestamp, value |
| `Optimal_Value` | Value ranges (lower and upper bound) per parameter and category |
| `category` | Air-quality categories (Excellent, Fine, Moderate, ...) |
| `Server_Table`, `MQTT_Message_Info`, `Favorite_Station2`, `Station_Coordinates`, `Results_View`, `Optimal_Value_Info`, `Connected_Stations`, `Sulfur_dioxide_Count`, `Carbon_monoxide_Count` | Other tables and views shown in the windows and reports: servers, MQTT messages, favourite stations, aggregated counts |

## Project structure

```
ProjectDB/
├── MainWindow.xaml      # login window
├── DBWindow.xaml        # admin window (tables + reports)
├── DBWindow2.xaml       # restricted user window
├── DBConnection.cs      # Npgsql connection wrapper
├── DataSet*.xsd         # typed datasets used as report data sources
└── Report*.rdlc         # report layouts
```

## Getting started

**Requirements:** Windows, Visual Studio with the .NET desktop workload, and PostgreSQL running on `localhost:5432`.

1. Clone the repository and open `ProjectDB.sln` in Visual Studio. The NuGet packages are included in the `packages/` folder.
2. Create a PostgreSQL database named `ProjectDB` with the tables and views listed above. The schema script is not included in this repository yet.
3. Build and run the project, then sign in with a PostgreSQL user.

## Limitations

- The database schema and sample data are not in the repository.
- Report paths are hard-coded as absolute paths in `DBWindow.xaml.cs` and `DBWindow2.xaml.cs`, so the reports open only after these paths are changed to point to the `.rdlc` files on your machine.
- The database connection settings (host, port, database, credentials) are hard-coded in the source code instead of a config file.
- Some report queries insert user input with string interpolation instead of SQL parameters.
- The user interface is in Ukrainian.
