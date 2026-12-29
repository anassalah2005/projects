# HANDOVER: Car Rental System

Received from Group 1. Reviewed by Anas before any code change.

## 1. What the app does and who uses it

A C# console app with numbered menus for a car rental office.

| User | What they can do |
|---|---|
| Manager | Add, list, search and remove vehicles, and change a vehicle's status |
| Customer | List vehicles, rent one, ask for a price, and see the vehicles they rented |

There are two vehicle types: **Sedan** (number of doors) and **SUV** (four-wheel drive or not). All data is kept in memory and is lost when the app closes.

## 2. How to run it

1. Install the .NET 10 SDK.
2. Clone the repository and switch to the branch:
   ```
   git clone https://github.com/anassalah2005/projects.git
   cd projects
   git checkout project-2
   ```
3. Run:
   ```
   cd project-2/src
   dotnet run
   ```

No database is needed yet. The build succeeds with no errors and 16 nullable warnings.

A new run has no vehicles. To try renting: choose `2` (Manager), add a vehicle, choose `6` (Exit), enter customer details, then choose `2` (Rent a Vehicle).

## 3. Class diagram

```mermaid
classDiagram
    class Vehicle {
        <<abstract>>
        +int ID
        +string Name
        +VehicleStatus Status
        +ChangeStatus(status)
        +CalculateRentalCost(days)* double
        +DisplayInfo()
    }
    class Sedan {
        -double _pricePerDay
        -int _numberOfDoors
    }
    class SUV {
        -double _pricePerDay
        -bool _fourWheelDrive
    }
    class VehicleStatus {
        <<enumeration>>
        Available
        Rented
        Maintenance
    }
    class IVehicleService {
        <<interface>>
        +AddVehicle()
        +DisplayVehicles()
        +FindVehicle(search) Vehicle
        +UpdateStatus() bool
        +RemoveVehicle() bool
        +countVehicles() int
    }
    class VehicleManager
    class User {
        +string Name
        +int PhoneNumber
        +RentVehicle(service)
        +PriceEnquire(service)
        +displayRentedVehicles()
    }
    class ManagerMenu
    class UserMenu

    Vehicle <|-- Sedan
    Vehicle <|-- SUV
    Vehicle --> VehicleStatus
    IVehicleService <|.. VehicleManager
    VehicleManager o-- Vehicle
    User o-- Vehicle : rented
    ManagerMenu --> IVehicleService
    UserMenu --> IVehicleService
    UserMenu --> User
```

`Program` creates one `VehicleManager` and passes it to the menus.

**One action followed to where it is saved:** `Program` → `ManagerMenu.Show` (option 1) → `VehicleManager.AddVehicle` → `new Sedan` or `new SUV` → added to the `vehicles` list in memory.

## 4. Business rules and where they live

| Rule | Class and method |
|---|---|
| A new vehicle is Available | `Vehicle` constructor |
| Each vehicle gets a new ID | `Vehicle` constructor (static counter) |
| Only an Available vehicle can be rented | `User.RentVehicle` |
| Renting changes the status to Rented | `User.RentVehicle` |
| Rental cost = price per day × days | `Sedan` and `SUV`, `CalculateRentalCost` |
| Rental days must be more than 0 | `User.RentVehicle`, `User.PriceEnquire` |
| Price and number of doors must be more than 0 | `VehicleManager.AddVehicle` |
| Vehicle name cannot be empty | `VehicleManager.AddVehicle` |
| Customer name cannot be empty | `Program.Main` |

## 5. Problems found

### 5.1 Bugs

| # | Where | Problem | Why it matters |
|---|---|---|---|
| 1 | `Program.Main`, case 2 | After the manager exits, the app asks for customer details and opens the customer menu | The manager cannot simply leave |
| 2 | `Program.Main` | The app ends after one session and there is no main menu loop | A customer who logs in directly never sees any vehicle |
| 3 | `VehicleManager.RemoveVehicle`, `UpdateStatus` | `Name.Contains` matches any part of a name | Typing `a` removes or changes the wrong vehicle |
| 4 | `VehicleManager.FindVehicle` | ID and partial name are checked together | Searching `2` can return "Peugeot 2008" (ID 1) instead of ID 2 |
| 5 | `VehicleManager`, all searches | Search is case-sensitive | `kia` does not find `Kia` |
| 6 | `VehicleManager.AddVehicle` | `NaN` is accepted as a price | Rental costs become `NaN` |
| 7 | `VehicleManager.AddVehicle` | `Y` and `N` are rejected | Correct answers are refused |
| 8 | `Program.Main` | SSN is an `int` | A 14-digit national ID is rejected |
| 9 | `Program.Main`, `User` | Phone number is an `int` | The leading zero is lost and `+20...` is rejected |
| 10 | All menus | End of input (Ctrl+Z) is not handled | The menu repeats "Invalid input!" forever |
| 11 | `VehicleManager.RemoveVehicle` | A rented vehicle can be removed | The office would lose track of a car a customer has |
| 12 | `VehicleManager.UpdateStatus` | A vehicle can be set to Rented without any customer | Status and rentals do not agree |

### 5.2 Design problems

| # | Where | Problem | Principle and why |
|---|---|---|---|
| 13 | `VehicleManager`, `User` | Business logic is mixed with `Console` input and output | SRP: a change to the screen forces a change to the rules |
| 14 | `User` | Holds customer data and also runs renting, price enquiry and display | SRP |
| 15 | `IVehicleService` | Methods take no data because they read from the console | The service cannot be reused or tested |
| 16 | `Vehicle._id` | Public field next to a read-only `ID` property | Encapsulation: any code can change an ID |
| 17 | `Sedan`, `SUV` | Same price field and same cost calculation | Repeated code: a fix must be made twice |
| 18 | `VehicleManager` | Search code is written three times | Repeated code |
| 19 | `User` | Rental days input is written twice | Repeated code |
| 20 | `VehicleManager.AddVehicle` | A new type needs changes inside this method | Open/Closed |
| 21 | `Sedan`, `SUV`, price | Money is `double` | Rounding errors; `decimal` is the right type |

### 5.3 Missing features

| # | Problem | Why it matters |
|---|---|---|
| 22 | Nothing is saved | All data is lost on exit |
| 23 | No way to return a vehicle | A customer cannot end a rental |
| 24 | No rental record (who, when, how long, cost) | The office has no history |
| 25 | No business key such as a plate number | Two vehicles with the same name cannot be told apart |

### 5.4 Smaller problems

| # | Where | Problem |
|---|---|---|
| 26 | `UserMenu`, option 1 | Says "Available Vehicles" but lists all vehicles |
| 27 | `VehicleManager.DisplayVehicles` | The condition is always true and fills a list that is never read |
| 28 | `VehicleManager.AddVehicle` | The duplicate ID check can never be true, and its `throw` is never caught |
| 29 | `VehicleManager.UpdateStatus` | Asks for the new status before checking that the vehicle exists |
| 30 | `countVehicles`, `displayRentedVehicles` | Names are not PascalCase; `countVehicles` is never used |
| 31 | Both menus | Use `while`; the requirements ask for `do-while` |
| 32 | Folders | See the structure details below |
| 33 | Whole project | 16 nullable warnings |

**Structure details (problem 32):**

- `Managers/` mixes a model (`User`) with business logic (`VehicleManager`).
- `Services/` holds the two menus, which are screen code, not services.
- `VehicleStatus.cs` sits in the root instead of `Models/`.
- There is no `Data/` folder for database code.
- `Program.cs` repeats the same customer input code twice.

### 5.5 Input and validation

| # | Where | Problem | Why it matters |
|---|---|---|---|
| 34 | `Program.Main` | Any wrong input at login, SSN, name or phone closes the app | One typing mistake means starting again |
| 35 | `Program.Main` | Negative and too short SSN and phone numbers are accepted | Customer data cannot be trusted |
| 36 | `User.RentVehicle` | Asks for the number of days before checking that the vehicle is available | The customer types data for nothing |
| 37 | `Vehicle`, `Sedan`, `SUV` | Constructors accept any value; checks exist only in `AddVehicle` | Encapsulation: other code can create a vehicle with a negative price |

## 6. What works well and must stay

- The abstract `Vehicle` class with `Sedan` and `SUV` as subclasses.
- Menus receive `IVehicleService` through their constructors.
- Numbered menus with `switch`.
- Most number input is checked with `TryParse`, so wrong text does not crash the app.
- Only Available vehicles can be rented.
- The `VehicleStatus` enum instead of free text.

## 7. Business ideas for later

These are not defects. They are ideas for what the business could ask for next, and are not part of the fixes.

- Rental start and return dates, with a late return fee.
- A deposit when renting.
- Booking a vehicle for a future date.
- Filtering vehicles by type or price.
- A maintenance history for each vehicle.
- A password for the manager.
