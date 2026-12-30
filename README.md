# Outpatient Appointment Booking System (PhongKhamDaKhoa)

A web system that helps small and medium-sized clinics manage outpatient appointments. This was my major project in Management Information Systems at Ho Chi Minh City Open University (2026).

## Problem

Booking by phone, at the front desk or in spreadsheets leads to double-booking, peak-hour overload, missed appointments and limited data for management.

I compared BookingCare, YouMed and Medpro. From their public versions and documents, I did not find a clear mechanism for suggesting time slots from occupancy data or warning a single clinic about overload.

## Users

| Role | Main tasks |
|---|---|
| Patient | Register, book, view and cancel appointments, receive notifications |
| Receptionist | Look up and check in patients, record no-shows, manage time slots |
| Doctor | View the patient list, update examination status |
| Administrator | Manage accounts and settings, view statistics |

## Business analysis and design

- 13 business rules and 11 use cases
- Activity and sequence diagrams, including the appointment status lifecycle
- 9-table database design
- 16 functional test cases, all recorded as passed

Key rules include blocking double-booking, warning when a slot reaches the configured threshold (default 80%), suggesting slots with the lowest occupancy and enforcing a cancellation deadline.

### Use case diagram
![Use case diagram](docs/use-case.png)

### Booking activity diagram
![Booking activity diagram](docs/activity-booking.png)

### Entity relationship diagram
![Entity relationship diagram](docs/erd.png)

## Screenshots

### Alternative slot suggestions
![Slot suggestion screen](docs/slot-suggestion.png)

### Booking statistics (sample data)
![Statistics screen](docs/statistics.png)

## Technology

ASP.NET Core MVC and Web API (.NET 10), Entity Framework Core (Code First), SQL Server / LocalDB, Bootstrap, JavaScript, Chart.js, Swagger. The code is organized into Controller, Service and Data layers.

## Getting started

Requirements: .NET 10 SDK, SQL Server or LocalDB, and an IDE such as Visual Studio or VS Code.

```bash
git clone https://github.com/nanh2907/PhongKhamDaKhoa.git
cd PhongKhamDaKhoa
```

Set `ConnectionStrings:DefaultConnection` in `appsettings.json` for your machine, for example:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PhongKhamDB;Trusted_Connection=True;MultipleActiveResultSets=true"
```

Then run:

```bash
dotnet tool install --global dotnet-ef   # if not installed
dotnet restore
dotnet ef database update
dotnet run
```

Sample data is seeded at startup. Check `Properties/launchSettings.json` for the local URL. In the Development environment, Swagger is available at `/swagger`.

## Future work

Add automated tests for the key business rules: double-booking, occupancy rate, slot suggestion and cancellation deadline.
