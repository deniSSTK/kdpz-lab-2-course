using System;

namespace Models
{
    /// <summary>
    /// Abstract base class representing a user in the recruitment system.
    /// Provides common properties for all user types.
    /// </summary>
    public abstract class User
    {
        /// <summary>
        /// Gets or sets the unique identifier for the user
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the password of the user
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Initializes a new instance of the User class
        /// </summary>
        /// <param name="id">The unique identifier</param>
        /// <param name="email">The email address</param>
        /// <param name="password">The password</param>
        protected User(int id, string email, string password)
        {
            Id = id;
            Email = email ?? throw new ArgumentNullException(nameof(email));
            Password = password ?? throw new ArgumentNullException(nameof(password));
        }

        /// <summary>
        /// Returns a string representation of the user
        /// </summary>
        /// <returns>User information</returns>
        public override string ToString()
        {
            return $"ID: {Id}, Email: {Email}";
        }
    }
}
