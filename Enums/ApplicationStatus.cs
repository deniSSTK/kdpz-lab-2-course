using System;

namespace Enums
{
    /// <summary>
    /// Represents the status of an application in the recruitment process.
    /// Follows a state machine pattern: Draft -> Submitted -> UnderReview -> Interview -> Accepted/Rejected
    /// </summary>
    public enum ApplicationStatus
    {
        /// <summary>
        /// Application is being created but not yet submitted
        /// </summary>
        Draft = 0,
        
        /// <summary>
        /// Application has been submitted by the candidate
        /// </summary>
        Submitted = 1,
        
        /// <summary>
        /// Application is under review by the employer
        /// </summary>
        UnderReview = 2,
        
        /// <summary>
        /// Candidate has been selected for interview
        /// </summary>
        Interview = 3,
        
        /// <summary>
        /// Application has been accepted
        /// </summary>
        Accepted = 4,
        
        /// <summary>
        /// Application has been rejected
        /// </summary>
        Rejected = 5
    }
}
