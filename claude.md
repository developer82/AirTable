# General Principles
- Prioritize my project's local code structure and logic above all else.

## Writing Tests
- Write tests for every new code introduced, or any code that changes.
- Tests for namespace AirTable should be written in AEye.Tests project. Make sure that tests are written and mainteined in directories per project being tested and logic.
- When writing tests, make sure to cover both positive and negative scenarios to ensure comprehensive test coverage.
- Use descriptive test names that clearly indicate the purpose of the test and the expected outcome.
- Test coverage should be 80%.

## Development Guidelines
- Follow the existing coding style and conventions used in the project to maintain consistency and readability.
- When implementing new features, make sure it has tests that cover the new functionality and run those tests to ensure that the new code is working correctly and does not introduce any new issues or bugs.
- Write clean, maintainable and reusable code that is easy to understand and modify in the future.
- Break down complex problems into smaller, manageable pieces to make it easier to implement and test the code.
- Use meaningful variable and function names that clearly indicate their purpose and functionality.
- Add logging to operation being done in key points (like when doing some actions) and in logical points so it will be easy to track what's going on on production via logs.
- Wrap logic, repository and services methods in try-catch scopes. If needed also include a finaly.
- If statments should alway execute a code block in curly braces, even if it's just one line of code.

## Documentation
- Maintain `Docs/features.md` file that documents the features of the application in detail. This file should provide a comprehensive overview of the functionality and capabilities of the application, including any specific behaviors, limitations, or requirements.
- Document any new features or changes to existing features in the `docs/features.md` file as they are implemented.
- Use clear and concise language in the documentation to make it easy for users to understand the features and functionality of the application.

## Project Structure
The following outlines the projects in this .NET solution and their relationships:
- AirTable.API - A .NET minimal web api project. Implementing a Restful API using FastEndpoints framework (https://fast-endpoints.com/). Referencing AirTable.Interfaces, AirTable.Infrastructure, AirTable.Application, AirTable.Domain
- AirTable.Interfaces - A class library project containing obly interfaces that will be used across the application (all other projects has a reference to this project)
- AirTable.Infrastructure - A class library project containing services that serves the application such as 3rd party services communication, database persistence implementation, cache implementation. References AirTable.Interfaces, AirTable.Domain.
- AirTable.Application - A class library project containing concreat business logic for project requirements. References AirTable.Interfaces, AirTable.Domain
- AirTable.Domain - A class library project containing the different objects for this project (all other projects has a reference to this project) - Manage the different object in a folder structure: Entities, ValueObjects, Enums, Exceptions

## Coding Guidelines
- Use abstractions using interfaces for business and services, with implementation in the appropriate class library.
- Each project should define it's own dependencies (DI) in a class file in the root of the project called `DependencyInjection.cs` that is called and registered by the API project (an extenssion to web API host Services).
- The API project should have the following structure:
  - API endpoints should reside in `Endpoints` folder, with sub-folders per Restful domain. File name convention should describe the the action ending with "Endpoint".
  - Endpoints request, response, mapping, and validation should reside in `Contracts` folder under an appropriate sub-folder (`Requests`, `Responses`, `Mappings`, `Validators`).
