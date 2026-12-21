# Wirachain Backend

Backend API for **Wirachain**, a healthcare platform for managing clinics, doctors, patients, medical consultations, exams and patient data-sharing permissions. It stores data in MySQL, syncs patient records with an external FHIR R4 server, and records access-permission grants/revokes on an Ethereum smart contract.

## Technologies

- .NET 8 / ASP.NET Core Web API (C#)
- Entity Framework Core + MySQL
- JWT Bearer authentication and BCrypt
- AutoMapper
- Swagger / OpenAPI (Swashbuckle)
- HL7 FHIR R4 (`Hl7.Fhir.R4`)
- Nethereum (Ethereum integration)
- xUnit + Moq
- Docker

## Features

- User registration/login with JWT; password hashing and password patch endpoints
- CRUD and paginated search for clinics, clinic administrators, doctors, medical specialties, medical tests and patients
- Medical consultations linking a patient, doctor and clinic, including associated tests
- Patient–clinic permission lifecycle (request/approve/revoke) with on-chain grant/revoke events
- Patient record creation/update/delete through an external FHIR R4 server
- Global exception handling middleware, CORS, lowercase routes and enum serialization
- Swagger UI with a dark theme at `/swagger`

## Getting started

Prerequisites: .NET 8 SDK, MySQL, and optionally a FHIR server and Ethereum RPC/ABI dispatcher.

Configure `appsettings.json` (or environment variables) with:

- `ConnectionStrings:WiraChainDbConnection`
- `JwtSettings` (secret key, issuer, audience, expiration)
- `FhirSettings:BaseUrl`
- `EthereumSettings` (RPC URL, ABI dispatcher URL and contract address)

> `Program.cs` no longer deletes the database at startup. `EnsureCreated()` creates a missing schema but **does not update an existing one**; a reviewed migration and backup are required before using the new fields and tables with an existing database. Do not use real patient data with this prototype.

### Experimental clinical model

- Clinic requests/responses support optional `ipressCode`; doctor requests/responses support optional `medicalRegistrationNumber`. Neither is checked against an official registry.
- A medical consultation creation request may include `prescriptionItems`, each containing `medication`, `dose`, `route`, `frequency`, `duration`, and optional `instructions`. The consultation detail response returns the items. An empty list creates no prescription.
- This is a prototype record, not a signed or legally valid prescription. The current frontend does not provide these fields. End-to-end persistence, authorization and consent enforcement need further verification before any clinical use.

```bash
dotnet restore
dotnet run
```

API docs are available at `http://localhost:<port>/swagger`. Endpoints are versioned under `/api/v0/` (e.g. `auth`, `clinics`, `doctors`, `patients`, `medicalconsultations`, `patientclinicpermissions`).

Run the tests with:

```bash
dotnet test
```

Build and run the container:

```bash
docker build -t wirachain-backend .
docker run -p 8080:8080 wirachain-backend
```
