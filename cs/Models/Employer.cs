using System;

namespace Models
{
    /// <summary>
    /// Represents an employer user in the recruitment system.
    /// Inherits from User and adds employer-specific properties.
    /// </summary>
    public class Employer : User
    {
        /// <summary>
        /// Gets or sets the name of the company
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the industry in which the company operates
        /// </summary>
        public string Industry { get; set; }

        /// <summary>
        /// Initializes a new instance of the Employer class
        /// </summary>
        /// <param name="id">The unique identifier</param>
        /// <param name="email">The email address</param>
        /// <param name="password">The password</param>
        /// <param name="companyName">The name of the company</param>
        /// <param name="industry">The industry of the company</param>
        public Employer(int id, string email, string password, string companyName, string industry)
            : base(id, email, password)
        {
            CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
            Industry = industry ?? throw new ArgumentNullException(nameof(industry));
        }

        /// <summary>
        /// Returns a string representation of the employer
        /// </summary>
        /// <returns>Employer information including company details</returns>
        public override string ToString()
        {
            return $"Employer: {CompanyName} | {base.ToString()} | Industry: {Industry}";
        }
    }
}
