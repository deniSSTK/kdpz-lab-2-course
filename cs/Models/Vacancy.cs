using System;
using System.Collections.Generic;

namespace Models
{
    /// <summary>
    /// Represents a job vacancy in the recruitment system.
    /// Contains job details and requirements through aggregation.
    /// </summary>
    public class Vacancy
    {
        /// <summary>
        /// Gets or sets the unique identifier for the vacancy
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the title of the vacancy
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the salary offered for the vacancy
        /// </summary>
        public decimal Salary { get; set; }

        /// <summary>
        /// Gets or sets the status of the vacancy
        /// </summary>
        public VacancyStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the employer who created this vacancy
        /// </summary>
        public Employer Employer { get; set; }

        /// <summary>
        /// Gets the list of requirements for this vacancy (aggregation)
        /// </summary>
        public List<Requirement> Requirements { get; private set; }

        /// <summary>
        /// Initializes a new instance of the Vacancy class
        /// </summary>
        /// <param name="id">The unique identifier</param>
        /// <param name="title">The vacancy title</param>
        /// <param name="salary">The offered salary</param>
        /// <param name="employer">The employer creating the vacancy</param>
        public Vacancy(int id, string title, decimal salary, Employer employer)
        {
            Id = id;
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Salary = salary;
            Employer = employer ?? throw new ArgumentNullException(nameof(employer));
            Status = VacancyStatus.Open;
            Requirements = new List<Requirement>();
        }

        /// <summary>
        /// Adds a requirement to the vacancy
        /// </summary>
        /// <param name="requirement">The requirement to add</param>
        public void AddRequirement(Requirement requirement)
        {
            if (requirement != null && !Requirements.Contains(requirement))
            {
                Requirements.Add(requirement);
            }
        }

        /// <summary>
        /// Removes a requirement from the vacancy
        /// </summary>
        /// <param name="requirement">The requirement to remove</param>
        public void RemoveRequirement(Requirement requirement)
        {
            Requirements.Remove(requirement);
        }

        /// <summary>
        /// Closes the vacancy
        /// </summary>
        public void CloseVacancy()
        {
            Status = VacancyStatus.Closed;
        }

        /// <summary>
        /// Reopens the vacancy
        /// </summary>
        public void ReopenVacancy()
        {
            Status = VacancyStatus.Open;
        }

        /// <summary>
        /// Returns a string representation of the vacancy
        /// </summary>
        /// <returns>Vacancy information including requirements</returns>
        public override string ToString()
        {
            var requirementsStr = Requirements.Count > 0 
                ? string.Join("; ", Requirements) 
                : "No requirements";
            
            return $"Vacancy: {Title} | Salary: ${Salary:N2} | Status: {Status} | Company: {Employer.CompanyName} | Requirements: {requirementsStr}";
        }
    }

    /// <summary>
    /// Defines the status of a vacancy
    /// </summary>
    public enum VacancyStatus
    {
        /// <summary>
        /// Vacancy is open for applications
        /// </summary>
        Open = 0,
        
        /// <summary>
        /// Vacancy is closed for applications
        /// </summary>
        Closed = 1,
        
        /// <summary>
        /// Vacancy has been filled
        /// </summary>
        Filled = 2
    }
}
