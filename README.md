# Student Directory API

## Project Overview

A RESTful Web API built using ASP.NET Core that manages student records. The API supports retrieving all students, retrieving an individual student by ID, adding new students, and deleting existing students.

## Key Features

- Retrieve all student records using GET.
- Retrieve a student by ID using GET.
- Add a new student using POST.
- Delete a student using DELETE.
- Return student information in JSON format.
- Manage student records using an in-memory collection.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 8
- Visual Studio 2022
- REST API
- JSON

## Student Properties

| Property | Description |
|---|---|
| Id | Unique student identifier |
| Name | Student name |
| Email | Student email address |
| Department | Student department |

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/students` | Retrieve all students |
| GET | `/api/students/{id}` | Retrieve a student by ID |
| POST | `/api/students` | Add a new student |
| DELETE | `/api/students/{id}` | Delete a student by ID |

## Sample POST Request

```json
{
  "id": 4,
  "name": "Divya",
  "email": "divya@example.com",
  "department": "CSE"
}
```

## Project Structure

```text
Module-6-Student-Directory-API/
│
├── Controllers/
├── Program.cs
├── Student.cs
├── StudentDirectoryAPI.csproj
├── appsettings.json
├── appsettings.Development.json
├── README.md
└── .gitignore
```

## How to Run

1. Install Visual Studio 2022 and the .NET 8 SDK.
2. Clone this repository.
3. Open the `.csproj` file in Visual Studio 2022.
4. Build the project.
5. Press Ctrl + F5 to run the API.
6. Use the API endpoints with a browser or PowerShell.

## Testing

The following operations were tested successfully:

- GET all students.
- GET student by ID.
- POST a new student.
- DELETE a student.
- Verify student records after adding and deleting.

## Objective

To understand RESTful API development, HTTP methods, routing, JSON data exchange, and CRUD operations using ASP.NET Core Web API.