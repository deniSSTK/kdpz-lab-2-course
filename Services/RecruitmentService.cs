using System;
using System.Collections.Generic;
using System.Linq;
using Models;
using Enums;

namespace Services
{
    /// <summary>
    /// Service class that handles the business logic for the recruitment system.
    /// Implements core functionality for managing candidates, employers, vacancies, and applications.
    /// </summary>
    public class RecruitmentService
    {
        private readonly List<Candidate> _candidates;
        private readonly List<Employer> _employers;
        private readonly List<Vacancy> _vacancies;
        private readonly List<Application> _applications;
        private int _nextCandidateId;
        private int _nextEmployerId;
        private int _nextVacancyId;
        private int _nextApplicationId;

        /// <summary>
        /// Initializes a new instance of the RecruitmentService class
        /// </summary>
        public RecruitmentService()
        {
            _candidates = new List<Candidate>();
            _employers = new List<Employer>();
            _vacancies = new List<Vacancy>();
            _applications = new List<Application>();
            _nextCandidateId = 1;
            _nextEmployerId = 1;
            _nextVacancyId = 1;
            _nextApplicationId = 1;
        }

        /// <summary>
        /// Creates a new candidate in the system
        /// </summary>
        /// <param name="email">The candidate's email</param>
        /// <param name="password">The candidate's password</param>
        /// <param name="fullName">The candidate's full name</param>
        /// <param name="resumeURL">The URL to the candidate's resume</param>
        /// <returns>The created candidate</returns>
        public Candidate CreateCandidate(string email, string password, string fullName, string resumeURL)
        {
            var candidate = new Candidate(_nextCandidateId++, email, password, fullName, resumeURL);
            _candidates.Add(candidate);
            return candidate;
        }

        /// <summary>
        /// Creates a new employer in the system
        /// </summary>
        /// <param name="email">The employer's email</param>
        /// <param name="password">The employer's password</param>
        /// <param name="companyName">The company name</param>
        /// <param name="industry">The industry</param>
        /// <returns>The created employer</returns>
        public Employer CreateEmployer(string email, string password, string companyName, string industry)
        {
            var employer = new Employer(_nextEmployerId++, email, password, companyName, industry);
            _employers.Add(employer);
            return employer;
        }

        /// <summary>
        /// Creates a new vacancy for an employer
        /// </summary>
        /// <param name="employer">The employer creating the vacancy</param>
        /// <param name="title">The vacancy title</param>
        /// <param name="salary">The offered salary</param>
        /// <param name="requirements">The list of requirements for the vacancy</param>
        /// <returns>The created vacancy</returns>
        public Vacancy CreateVacancy(Employer employer, string title, decimal salary, List<Requirement> requirements = null)
        {
            var vacancy = new Vacancy(_nextVacancyId++, title, salary, employer);
            
            if (requirements != null)
            {
                foreach (var requirement in requirements)
                {
                    vacancy.AddRequirement(requirement);
                }
            }
            
            _vacancies.Add(vacancy);
            return vacancy;
        }

        /// <summary>
        /// Creates a new application for a candidate to a vacancy
        /// </summary>
        /// <param name="candidate">The candidate applying</param>
        /// <param name="vacancy">The vacancy being applied for</param>
        /// <returns>The created application</returns>
        public Application CreateApplication(Candidate candidate, Vacancy vacancy)
        {
            if (vacancy.Status != VacancyStatus.Open)
                throw new InvalidOperationException("Cannot apply to a closed or filled vacancy.");

            var existingApplication = _applications.FirstOrDefault(a => 
                a.Candidate.Id == candidate.Id && a.Vacancy.Id == vacancy.Id);
            
            if (existingApplication != null)
                throw new InvalidOperationException("Candidate has already applied to this vacancy.");

            var application = new Application(_nextApplicationId++, candidate, vacancy);
            _applications.Add(application);
            return application;
        }

        /// <summary>
        /// Submits an application (changes status from Draft to Submitted)
        /// </summary>
        /// <param name="application">The application to submit</param>
        public void SubmitApplication(Application application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            application.Submit();
        }

        /// <summary>
        /// Updates the status of an application through the state machine
        /// </summary>
        /// <param name="application">The application to update</param>
        /// <param name="newStatus">The new status to set</param>
        public void UpdateApplicationStatus(Application application, ApplicationStatus newStatus)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            switch (newStatus)
            {
                case ApplicationStatus.Submitted:
                    application.Submit();
                    break;
                case ApplicationStatus.UnderReview:
                    application.StartReview();
                    break;
                case ApplicationStatus.Interview:
                    application.ScheduleInterview();
                    break;
                case ApplicationStatus.Accepted:
                    application.Accept();
                    break;
                case ApplicationStatus.Rejected:
                    application.Reject();
                    break;
                default:
                    throw new ArgumentException($"Cannot transition to status: {newStatus}");
            }
        }

        /// <summary>
        /// Searches for vacancies based on a keyword in the title
        /// </summary>
        /// <param name="keyword">The keyword to search for</param>
        /// <returns>List of matching vacancies</returns>
        public List<Vacancy> SearchVacancies(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Vacancy>();

            return _vacancies.Where(v => 
                v.Status == VacancyStatus.Open && 
                v.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Gets all open vacancies
        /// </summary>
        /// <returns>List of all open vacancies</returns>
        public List<Vacancy> GetAllOpenVacancies()
        {
            return _vacancies.Where(v => v.Status == VacancyStatus.Open).ToList();
        }

        /// <summary>
        /// Gets all applications for a specific vacancy
        /// </summary>
        /// <param name="vacancy">The vacancy to get applications for</param>
        /// <returns>List of applications for the vacancy</returns>
        public List<Application> GetApplicationsForVacancy(Vacancy vacancy)
        {
            if (vacancy == null)
                throw new ArgumentNullException(nameof(vacancy));

            return _applications.Where(a => a.Vacancy.Id == vacancy.Id).ToList();
        }

        /// <summary>
        /// Gets all applications submitted by a specific candidate
        /// </summary>
        /// <param name="candidate">The candidate to get applications for</param>
        /// <returns>List of applications by the candidate</returns>
        public List<Application> GetApplicationsByCandidate(Candidate candidate)
        {
            if (candidate == null)
                throw new ArgumentNullException(nameof(candidate));

            return _applications.Where(a => a.Candidate.Id == candidate.Id).ToList();
        }

        /// <summary>
        /// Gets a candidate by ID
        /// </summary>
        /// <param name="id">The candidate ID</param>
        /// <returns>The candidate if found, null otherwise</returns>
        public Candidate GetCandidateById(int id)
        {
            return _candidates.FirstOrDefault(c => c.Id == id);
        }

        /// <summary>
        /// Gets an employer by ID
        /// </summary>
        /// <param name="id">The employer ID</param>
        /// <returns>The employer if found, null otherwise</returns>
        public Employer GetEmployerById(int id)
        {
            return _employers.FirstOrDefault(e => e.Id == id);
        }

        /// <summary>
        /// Gets a vacancy by ID
        /// </summary>
        /// <param name="id">The vacancy ID</param>
        /// <returns>The vacancy if found, null otherwise</returns>
        public Vacancy GetVacancyById(int id)
        {
            return _vacancies.FirstOrDefault(v => v.Id == id);
        }

        /// <summary>
        /// Gets an application by ID
        /// </summary>
        /// <param name="id">The application ID</param>
        /// <returns>The application if found, null otherwise</returns>
        public Application GetApplicationById(int id)
        {
            return _applications.FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// Gets all candidates in the system
        /// </summary>
        /// <returns>List of all candidates</returns>
        public List<Candidate> GetAllCandidates()
        {
            return _candidates.ToList();
        }

        /// <summary>
        /// Gets all employers in the system
        /// </summary>
        /// <returns>List of all employers</returns>
        public List<Employer> GetAllEmployers()
        {
            return _employers.ToList();
        }

        /// <summary>
        /// Gets all vacancies in the system
        /// </summary>
        /// <returns>List of all vacancies</returns>
        public List<Vacancy> GetAllVacancies()
        {
            return _vacancies.ToList();
        }

        /// <summary>
        /// Gets all applications in the system
        /// </summary>
        /// <returns>List of all applications</returns>
        public List<Application> GetAllApplications()
        {
            return _applications.ToList();
        }
    }
}
