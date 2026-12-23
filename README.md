# User Management API

## Project Overview

The User Management API is an ASP.NET Core Web API developed
for TechHive Solutions to help the HR and IT departments
manage user records.

The API supports CRUD operations, input validation,
token-based authentication, request logging, and error handling.

## Technologies Used

- C#
- ASP.NET Core
- Minimal APIs
- JSON
- REST Client

## Features

- Retrieve all users.
- Retrieve a user by ID.
- Add a new user.
- Update an existing user.
- Delete a user.
- Validate user input.
- Handle errors and exceptions.
- Authenticate requests using a token.
- Log HTTP requests and responses.

## User Model

Each user contains the following properties:

| Property | Data Type |
|----------|-----------|
| Id | int |
| Name | string |
| Email | string |
| Department | string |

Example:

```json
{
    "id": 1,
    "name": "Sara",
    "email": "sara@example.com",
    "department": "IT"
}
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /users | Retrieve all users |
| GET | /users/{id} | Retrieve a user by ID |
| POST | /users | Create a new user |
| PUT | /users/{id} | Update an existing user |
| DELETE | /users/{id} | Delete a user |


## How to Run

1. Install the .NET SDK.
2. Open the project in Visual Studio Code.
3. Open the terminal in the project directory.
4. Run the following commands:

```bash
dotnet restore
dotnet run
```

5. Copy the application URL displayed in the terminal.
6. Update the host address in UserManagementAPI.http.


## Data Storage

The application uses an in-memory list to store users.
All changes are lost when the application restarts.

## Project Structure

```text
UserManagementAPI/
├── Properties/
├── Program.cs
├── User.cs
├── UserManagementAPI.csproj
├── UserManagementAPI.http
├── appsettings.json
├── appsettings.Development.json
└── README.md
```

## Microsoft Copilot Contributions

Microsoft Copilot helped improve the API by:

- Reviewing CRUD endpoints and HTTP status codes.
- Identifying bugs and suggesting fixes.
- Improving input validation and error handling.
- Reviewing middleware functionality and order.
- Improving token configuration.
- Generating and testing additional HTTP requests.

The project was successfully built with zero errors and warnings.