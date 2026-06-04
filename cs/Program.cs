using System;
using System.Collections.Generic;
using Models;
using Services;
using Enums;

namespace AutomatedRecruitmentSystem
{
    /// <summary>
    /// Main program class that demonstrates the Automated Recruitment System functionality.
    /// Shows the complete flow from employer creating a vacancy to candidate applying
    /// and application status tracking through the state machine.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Automated Recruitment System Demo ===\n");

            // Initialize the recruitment service
            var recruitmentService = new RecruitmentService();

            // Scenario 1: Employer creates a Vacancy with multiple Requirements
            Console.WriteLine("--- Scenario 1: Employer creates a Vacancy ---");
            
            // Create an employer
            var employer = recruitmentService.CreateEmployer(
                "john@techcorp.com", 
                "secure123", 
                "TechCorp Solutions", 
                "Information Technology"
            );
            Console.WriteLine($"Created: {employer}");

            // Create requirements for the vacancy
            var requirements = new List<Requirement>
            {
                new Requirement("5+ years of C# experience", RequirementImportance.High),
                new Requirement("Experience with .NET Core", RequirementImportance.High),
                new Requirement("SQL database knowledge", RequirementImportance.Medium),
                new Requirement("Cloud computing experience (AWS/Azure)", RequirementImportance.Medium),
                new Requirement("Team leadership skills", RequirementImportance.Low)
            };

            // Create a vacancy with requirements
            var vacancy = recruitmentService.CreateVacancy(
                employer, 
                "Senior C# Developer", 
                95000m, 
                requirements
            );
            Console.WriteLine($"Created: {vacancy}\n");

            // Scenario 2: Candidate searches for jobs and applies to a Vacancy
            Console.WriteLine("--- Scenario 2: Candidate searches and applies ---");
            
            // Create a candidate
            var candidate = recruitmentService.CreateCandidate(
                "alice@email.com", 
                "candidate123", 
                "Alice Johnson", 
                "https://resume.example.com/alice-johnson.pdf"
            );
            
            // Add skills to the candidate
            candidate.AddSkill("C#");
            candidate.AddSkill(".NET Core");
            candidate.AddSkill("SQL");
            candidate.AddSkill("AWS");
            candidate.AddSkill("Team Leadership");
            
            Console.WriteLine($"Created: {candidate}");

            // Search for vacancies
            var searchResults = recruitmentService.SearchVacancies("C#");
            Console.WriteLine($"\nFound {searchResults.Count} vacancies matching 'C#':");
            foreach (var v in searchResults)
            {
                Console.WriteLine($"  - {v.Title} at {v.Employer.CompanyName} (${v.Salary:N2})");
            }

            // Apply to the vacancy
            var application = recruitmentService.CreateApplication(candidate, vacancy);
            Console.WriteLine($"\nCreated application: {application}");

            // Submit the application
            recruitmentService.SubmitApplication(application);
            Console.WriteLine($"Application submitted. Status: {application.Status}\n");

            // Scenario 3: Track the Application status through a State Machine
            Console.WriteLine("--- Scenario 3: Application Status Tracking ---");
            Console.WriteLine($"Initial status: {application.Status}");

            // Move through the state machine
            Console.WriteLine("\nProgressing application through recruitment process:");
            
            // Submitted -> UnderReview
            recruitmentService.UpdateApplicationStatus(application, ApplicationStatus.UnderReview);
            Console.WriteLine($"Status updated to: {application.Status}");
            
            // UnderReview -> Interview
            recruitmentService.UpdateApplicationStatus(application, ApplicationStatus.Interview);
            Console.WriteLine($"Status updated to: {application.Status}");
            
            // Interview -> Accepted (for demonstration)
            recruitmentService.UpdateApplicationStatus(application, ApplicationStatus.Accepted);
            Console.WriteLine($"Status updated to: {application.Status}");
            
            Console.WriteLine($"\nFinal state: {application}");
            Console.WriteLine($"Application is in final state: {application.IsFinalState()}");

            // Display summary information
            Console.WriteLine("\n=== System Summary ===");
            Console.WriteLine($"Total Candidates: {recruitmentService.GetAllCandidates().Count}");
            Console.WriteLine($"Total Employers: {recruitmentService.GetAllEmployers().Count}");
            Console.WriteLine($"Total Vacancies: {recruitmentService.GetAllVacancies().Count}");
            Console.WriteLine($"Total Applications: {recruitmentService.GetAllApplications().Count}");

            // Show all applications for the vacancy
            Console.WriteLine($"\nApplications for '{vacancy.Title}':");
            var vacancyApplications = recruitmentService.GetApplicationsForVacancy(vacancy);
            foreach (var app in vacancyApplications)
            {
                Console.WriteLine($"  - {app}");
            }

            // Show all applications by the candidate
            Console.WriteLine($"\nApplications by '{candidate.FullName}':");
            var candidateApplications = recruitmentService.GetApplicationsByCandidate(candidate);
            foreach (var app in candidateApplications)
            {
                Console.WriteLine($"  - {app}");
            }

            Console.WriteLine("\n=== Demo Complete ===");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
