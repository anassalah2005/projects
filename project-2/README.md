# Car Rental System

A C# console app for a car rental office. Customers see the vehicles, ask for a price, rent and return. The manager looks after the vehicles and sees the revenue. All data is saved in SQL Server.

**Demo video:** [Watch the demo (2:45)](https://drive.google.com/file/d/1xvYQtLGpx3pdKZI_6XUhZnHBB2PtJ0wC/view)

## Team

- Anas

The first version was built by Group 1. What we received and the problems we found are in [HANDOVER.md](HANDOVER.md).

## What you need

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (it comes with Visual Studio, or install it with SQL Server Express)

To check them:

```
dotnet --version
sqllocaldb info
```

The second command should show `MSSQLLocalDB`.

## Run the app

```
git clone https://github.com/anassalah2005/projects.git
cd projects
git checkout project-2
cd project-2/src
dotnet run
```

## Create the database

You do not need to do anything by hand. The first `dotnet run`:

1. creates the database `CarRentalDb` on `(localdb)\MSSQLLocalDB`,
2. creates the tables and the report view with the EF Core migrations,
3. adds 6 starter vehicles, only if there are no vehicles yet.

To create the database without starting the app, run this inside `project-2/src`:

```
dotnet tool install --global dotnet-ef
dotnet ef database update
```

The connection uses your Windows account, so there is no password. To use another server, change the connection string in `src/Data/AppDbContext.cs`.

## Menus

| Customer | Manager |
|---|---|
| Display all vehicles | Add a vehicle |
| Rent a vehicle | Display all vehicles |
| Enquire about a rental price | Search by name or plate number |
| Display my rented vehicles | Update a vehicle's status |
| Return a vehicle | Update a vehicle's price |
| | Remove a vehicle |
| | Revenue report by vehicle type |

To log in as a customer, enter a 14-digit national ID, a name, and an 11-digit phone number that starts with `01`.

## Folders

| Folder | What is inside |
|---|---|
| `src/Models` | Vehicles, customers, rentals and the report rows |
| `src/Data` | Database context, configurations, migrations and starter data |
| `src/Interfaces`, `src/Services` | Business rules |
| `src/Menus` | Everything the user sees and types |
| `presentation` | Business slides |
