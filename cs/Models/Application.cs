using System;
using Enums;

namespace Models
{
    /// <summary>
    /// Represents a job application submitted by a candidate for a vacancy.
    /// Implements a state machine for application status tracking.
    /// </summary>
    public class Application
    {
        /// <summary>
        /// Gets or sets the unique identifier for the application
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets the candidate who submitted the application
        /// </summary>
        public Candidate Candidate { get; private set; }

        /// <summary>
        /// Gets the vacancy for which the application was submitted
        /// </summary>
        public Vacancy Vacancy { get; private set; }

        /// <summary>
        /// Gets or sets the current status of the application
        /// </summary>
        public ApplicationStatus Status { get; private set; }

        /// <summary>
        /// Gets or sets the date when the application was created
        /// </summary>
        public DateTime CreatedDate { get; private set; }

        /// <summary>
        /// Gets or sets the date when the application was last updated
        /// </summary>
        public DateTime LastUpdatedDate { get; private set; }

        /// <summary>
        /// Initializes a new instance of the Application class
        /// </summary>
        /// <param name="id">The unique identifier</param>
        /// <param name="candidate">The candidate applying</param>
        /// <param name="vacancy">The vacancy being applied for</param>
        public Application(int id, Candidate candidate, Vacancy vacancy)
        {
            Id = id;
            Candidate = candidate ?? throw new ArgumentNullException(nameof(candidate));
            Vacancy = vacancy ?? throw new ArgumentNullException(nameof(vacancy));
            Status = ApplicationStatus.Draft;
            CreatedDate = DateTime.Now;
            LastUpdatedDate = DateTime.Now;
        }

        /// <summary>
        /// Submits the application (Draft -> Submitted)
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when application is not in Draft status</exception>
        public void Submit()
        {
            if (Status != ApplicationStatus.Draft)
                throw new InvalidOperationException("Application can only be submitted from Draft status.");

            Status = ApplicationStatus.Submitted;
            LastUpdatedDate = DateTime.Now;
        }

        /// <summary>
        /// Moves the application to review (Submitted -> UnderReview)
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when application is not in Submitted status</exception>
        public void StartReview()
        {
            if (Status != ApplicationStatus.Submitted)
                throw new InvalidOperationException("Application can only be moved to review from Submitted status.");

            Status = ApplicationStatus.UnderReview;
            LastUpdatedDate = DateTime.Now;
        }

        /// <summary>
        /// Moves the application to interview stage (UnderReview -> Interview)
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when application is not in UnderReview status</exception>
        public void ScheduleInterview()
        {
            if (Status != ApplicationStatus.UnderReview)
                throw new InvalidOperationException("Application can only be moved to interview from UnderReview status.");

            Status = ApplicationStatus.Interview;
            LastUpdatedDate = DateTime.Now;
        }

        /// <summary>
        /// Accepts the application (Interview -> Accepted)
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when application is not in Interview status</exception>
        public void Accept()
        {
            if (Status != ApplicationStatus.Interview)
                throw new InvalidOperationException("Application can only be accepted from Interview status.");

            Status = ApplicationStatus.Accepted;
            LastUpdatedDate = DateTime.Now;
        }

        /// <summary>
        /// Rejects the application (Interview -> Rejected)
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when application is not in Interview status</exception>
        public void Reject()
        {
            if (Status != ApplicationStatus.Interview)
                throw new InvalidOperationException("Application can only be rejected from Interview status.");

            Status = ApplicationStatus.Rejected;
            LastUpdatedDate = DateTime.Now;
        }

        /// <summary>
        /// Checks if the application is in a final state (Accepted or Rejected)
        /// </summary>
        /// <returns>True if application is in final state, false otherwise</returns>
        public bool IsFinalState()
        {
            return Status == ApplicationStatus.Accepted || Status == ApplicationStatus.Rejected;
        }

        /// <summary>
        /// Returns a string representation of the application
        /// </summary>
        /// <returns>Application information including current status</returns>
        public override string ToString()
        {
            return $"Application #{Id}: {Candidate.FullName} -> {Vacancy.Title} | Status: {Status} | Created: {CreatedDate:yyyy-MM-dd HH:mm}";
        }
    }
}
