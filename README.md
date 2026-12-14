# MedChart
### Created by Gerard (Gerry) Kramer for COP4870 (Full-Stack App Development with C#) at FSU
### Submitted December 2025

## Overview
A .NET 8 / .NET MAUI application built in Visual Studio 2022. It demonstrates a simple medical chart workflow with CRUD operations and a REST API integration for Physicians.

## Tech Stack
- .NET 8
- .NET MAUI (client)
- ASP.NET Core Web API (server)
- Newtonsoft.Json (client-side HTTP serialization)

## Projects
- **CLI.MedChart** - Original console app implementation
- **MedChart.Maui** — MAUI UI (client)
- **Library.MedChart** — shared models + services (client uses WebRequestHandler here)
- **MedChart.API** — ASP.NET Core Web API (server)

## Features
### Console Application
1. The application allows for the creation of patients
    - The application tracks basic demographics like name, address, birthdate, race, and gender.
    - The application tracks medical notes including diagnoses and prescriptions
2. The application allows for the creation of physicians
    - The application tracks basic demographics like name, license number, graduation date, and specializations
3. The application allows for the creation of appointments
    - The application does not allow a physician to be double-booked
    - The application assumes that appointments may only be made from 8am to 5pm local time Monday through Friday.
### MAUI App
4. The application implements a full CRUD of patients, physicians, and appointments
5. The application implements navigation through AppShell
### RESTful WebAPI (Physicians)
6. The API implementation supports the following functionality for physicians:
    - Creating an entity
    - Reading all entities
    - Reading an entity by Id
    - Updating an entity
    - Deleting an entity
    - Searching for entities using a query

> Note: The API uses an in-memory FakeDatabase for this assignment, so data persists while the API is running but resets when the API restarts.

## How to Run (Visual Studio 2022)
1. Open the solution in Visual Studio 2022.
2. Set **Multiple startup projects**:
    - `MedChart.API` → Start
    - `MedChart.Maui` → Start
4. Run the solution.

> Note on running: If the MAUI client can’t reach the API, update `WebRequestHandler` to match the API’s HTTP port (`localhost` desktop, `10.0.2.2` Android emulator).

## Screenshots

MAUI Home Interface

![MAUI Home Interface](images/Maui_Home.png)

MAUI PhysiciansView Interface

![MAUI PhysiciansView Interface](images/Maui_PhysiciansView.png)

MAUI PhysicianDetailView Interface

![MAUI PhysicianDetailView Interface](images/Maui_PhysicianDetailView.png)

Swagger UI GET

![Swagger UI GET](images/get.png)

Swagger UI POST

![Swagger UI POST](images/post.png)

Swagger UI DELETE

![Swagger UI DELETE](images/delete.png)

## License
This project was created as part of an academic course. It is not licensed for reuse in commercial or production settings. Educational use is permitted with attribution.
