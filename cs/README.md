# Automated Recruitment System

A Software Construction Lab project implemented in C# (.NET Core Console Application) that demonstrates SOLID principles and Clean Code practices.

## Architecture

The system follows a clean architecture with the following structure:

```
/
|-- Models/           # Domain entities and business logic
|-- Services/         # Business service layer
|-- Enums/            # Enumeration types
|-- Program.cs        # Main application entry point
```

## Core Components

### Models

- **User** (Abstract Base Class)
  - Properties: Id, Email, Password
  - Base class for all user types

- **Candidate** (Inherits from User)
  - Properties: FullName, Skills (List<string>), ResumeURL
  - Methods: AddSkill(), RemoveSkill()

- **Employer** (Inherits from User)
  - Properties: CompanyName, Industry

- **Vacancy**
  - Properties: Title, Salary, Status, Employer, Requirements (Aggregation)
  - Methods: AddRequirement(), RemoveRequirement(), CloseVacancy(), ReopenVacancy()

- **Application**
  - Properties: Candidate, Vacancy (Association), Status, CreatedDate, LastUpdatedDate
  - State Machine: Draft -> Submitted -> UnderReview -> Interview -> Accepted/Rejected
  - Methods: Submit(), StartReview(), ScheduleInterview(), Accept(), Reject()

- **Requirement**
  - Properties: Description, Importance
  - Used in aggregation with Vacancy

### Enums

- **ApplicationStatus**: Draft, Submitted, UnderReview, Interview, Accepted, Rejected
- **VacancyStatus**: Open, Closed, Filled
- **RequirementImportance**: Low, Medium, High

### Services

- **RecruitmentService**
  - Handles all business logic
  - Manages candidates, employers, vacancies, and applications
  - Provides search and filtering capabilities

## Key Features Demonstrated

1. **SOLID Principles**
   - Single Responsibility: Each class has one purpose
   - Open/Closed: Classes are open for extension, closed for modification
   - Liskov Substitution: Derived classes can substitute base classes
   - Interface Segregation: Focused interfaces (implicit through method design)
   - Dependency Inversion: Service depends on abstractions

2. **Clean Code Practices**
   - Meaningful names and clear method signatures
   - XML documentation comments for all public members
   - Proper error handling with exceptions
   - Consistent formatting and structure

3. **Design Patterns**
   - State Pattern: Application status state machine
   - Aggregation: Vacancy contains Requirements
   - Association: Application links Candidate and Vacancy
   - Inheritance: Candidate and Employer inherit from User

## Demonstration Flow

The `Program.cs` demonstrates three main scenarios:

1. **Employer creates a Vacancy with multiple Requirements**
   - Creates an employer account
   - Defines job requirements with importance levels
   - Creates a vacancy with those requirements

2. **Candidate searches for jobs and applies to a Vacancy**
   - Creates a candidate profile with skills
   - Searches for relevant vacancies
   - Submits an application

3. **Application Status Tracking through State Machine**
   - Progresses application through recruitment stages
   - Demonstrates state transitions and validation
   - Shows final state determination

## How to Run

1. Ensure you have .NET 6.0 SDK installed
2. Navigate to the project directory
3. Run: `dotnet run`

The application will display a complete demonstration of the recruitment system functionality.

## Technical Specifications

- **Framework**: .NET Core 6.0
- **Language**: C# 10.0
- **Architecture**: Console Application
- **Pattern**: Clean Architecture with Service Layer
- **Documentation**: XML comments for all public APIs
