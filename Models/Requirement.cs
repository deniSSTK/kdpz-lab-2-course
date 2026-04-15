using System;

namespace Models
{
    /// <summary>
    /// Represents a specific requirement for a vacancy.
    /// Used in aggregation relationship with Vacancy class.
    /// </summary>
    public class Requirement
    {
        /// <summary>
        /// Gets or sets the description of the requirement
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the importance level of the requirement
        /// </summary>
        public RequirementImportance Importance { get; set; }

        /// <summary>
        /// Initializes a new instance of the Requirement class
        /// </summary>
        /// <param name="description">The requirement description</param>
        /// <param name="importance">The importance level of the requirement</param>
        public Requirement(string description, RequirementImportance importance)
        {
            Description = description ?? throw new ArgumentNullException(nameof(description));
            Importance = importance;
        }

        /// <summary>
        /// Returns a string representation of the requirement
        /// </summary>
        /// <returns>Formatted string containing description and importance</returns>
        public override string ToString()
        {
            return $"{Description} (Importance: {Importance})";
        }
    }

    /// <summary>
    /// Defines the importance level of a requirement
    /// </summary>
    public enum RequirementImportance
    {
        /// <summary>
        /// Nice to have skill
        /// </summary>
        Low = 0,
        
        /// <summary>
        /// Preferred skill
        /// </summary>
        Medium = 1,
        
        /// <summary>
        /// Must have skill
        /// </summary>
        High = 2
    }
}
