# ☁️ AWS S3 File Management Web API

## 🔹 Project Overview

This project demonstrates the implementation of a RESTful
Web API using ASP.NET Core and Amazon Simple Storage
Service (AWS S3) for cloud-based file management.

The application supports file upload, download and deletion,
along with file validation, exception handling and
application logging.

The project follows a layered architecture and interface-based
design to promote loose coupling, separation of concerns,
maintainability and testability.

Automated unit testing is incorporated to improve software
quality and validate application functionality.

## 🔹 Key Features

- AWS S3 cloud storage integration
- File upload, download and deletion
- RESTful API development
- File validation
- Interface-based service implementation
- Dependency Injection (DI)
- Exception handling
- Application logging for process and error tracking
- Layered application architecture
- Automated unit testing

## 🔹 Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core Web API | RESTful API development |
| Amazon S3 | Cloud-based object storage |
| AWS SDK for .NET | AWS service integration |
| Dependency Injection | Loose coupling and service management |
| Unit Testing | Automated software quality validation |
| Visual Studio 2022 | Development environment |
| Git & GitHub | Source control and version management |

## 🔹 System Architecture

The application is organised into controller, interface,
service, configuration and logging components.

This architecture promotes separation of concerns,
reusability, maintainability and testability.

<p align="center">
  <img src="S3_FileManagementSystem_architecturediagram.png"
       alt="AWS S3 File Management System Architecture"
       width="800">
</p>

## 🔹 SOLID Principles and Dependency Injection

The application uses interface-based service design to
reduce dependencies between components.

Service implementations are separated from their contracts
to improve maintainability, flexibility and testability.

The design supports the Single Responsibility Principle
and Dependency Inversion Principle.

## 🔹 File Validation and Exception Handling

File validation is separated from storage operations
to ensure files meet application requirements before
being processed.

A dedicated exception service supports consistent
error handling and improves application reliability.

## 🔹 Application Logging

The application incorporates a dedicated logging component
to record application activities and errors.

Process and error logs support application monitoring,
troubleshooting and maintenance.

## 🔹 Automated Unit Testing

A separate test project, S3.Demo.Test.Tests, contains
automated unit tests to validate file validation behaviour.

The objective is to improve software quality, identify
defects early and reduce regression risks.

## 🔹 Learning Objectives

This project was developed to demonstrate and strengthen
practical knowledge of:

- Modern .NET backend development
- AWS cloud service integration
- Cloud-based file management
- RESTful API design
- SOLID principles and dependency injection
- Exception handling and application logging
- Automated unit testing
- Maintainable and testable software architecture
