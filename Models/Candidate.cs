using System;
using System.Collections.Generic;

namespace Models
{
    /// <summary>
    /// Represents a candidate user in the recruitment system.
    /// Inherits from User and adds candidate-specific properties.
    /// </summary>
    public class Candidate : User
    {
        /// <summary>
        /// Gets or sets the full name of the candidate
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the list of skills possessed by the candidate
        /// </summary>
        public List<string> Skills { get; set; }

        /// <summary>
        /// Gets or sets the URL to the candidate's resume
        /// </summary>
        public string ResumeURL { get; set; }

        /// <summary>
        /// Initializes a new instance of the Candidate class
        /// </summary>
        /// <param name="id">The unique identifier</param>
        /// <param name="email">The email address</param>
        /// <param name="password">The password</param>
        /// <param name="fullName">The full name of the candidate</param>
        /// <param name="resumeURL">The URL to the resume</param>
        public Candidate(int id, string email, string password, string fullName, string resumeURL)
            : base(id, email, password)
        {
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            ResumeURL = resumeURL ?? throw new ArgumentNullException(nameof(resumeURL));
            Skills = new List<string>();
        }

        /// <summary>
        /// Adds a skill to the candidate's skill list
        /// </summary>
        /// <param name="skill">The skill to add</param>
        public void AddSkill(string skill)
        {
            if (!string.IsNullOrWhiteSpace(skill) && !Skills.Contains(skill))
            {
                Skills.Add(skill);
            }
        }

        /// <summary>
        /// Removes a skill from the candidate's skill list
        /// </summary>
        /// <param name="skill">The skill to remove</param>
        public void RemoveSkill(string skill)
        {
            Skills.Remove(skill);
        }

        /// <summary>
        /// Returns a string representation of the candidate
        /// </summary>
        /// <returns>Candidate information including skills</returns>
        public override string ToString()
        {
            return $"Candidate: {FullName} | {base.ToString()} | Skills: {string.Join(", ", Skills)} | Resume: {ResumeURL}";
        }
    }
}
