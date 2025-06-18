using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    /// <summary>
    /// Business‑layer representation of a system user.<br/>
    /// Validates credentials, handles authentication state via <see cref="Login"/>, and supports
    /// user‑initiated password changes.
    /// </summary>
    internal class UserBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly long id;
        private string password;
        private string email;
        private UserDAL dto;


        public const int MIN_PASSWORD_LENGTH = 6;
        public const int MAX_PASSWORD_LENGTH = 20;
        public const int MIN_EMAIL_LENGTH = 3;
        public const int MAX_EMAIL_LENGTH = 254;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserBL"/> class.
        /// </summary>
        /// <param name="id">Unique numeric identifier assigned by the system.</param>
        /// <param name="email">User's e‑mail address (must contain an <c>@</c> and a dot).</param>
        /// <param name="password">Initial password that must satisfy length and complexity rules.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="password"/> fails complexity requirements or <paramref name="email"/> is invalid.
        /// </exception>
        public UserBL (long id, string email, string password)
        {
            this.id = id;
            Password = password;
            Email = email;
            dto = new UserDAL(Id, Email, Password);
            dto.Save();
            Log.Info($"User with email {email} and id {id} created successfully.");
        }


        ///<summary>
        /// Initializes a new instance of the <see cref="UserBL"/> class from a data access layer user object.
        /// Does not persist or save the user again.
        /// </summary>
        /// <param name="dto">The <see cref="UserDAL"/> data transfer object to wrap.</param>
        public UserBL(UserDAL dto)
        {
            this.id = dto.Id;
            Email = dto.Email;
            Password = dto.Password;
            this.dto = dto;
            Log.Info($"User with email {email} and id {id} loaded from database.");
        }

        /// <summary>
        /// Gets the immutable user identifier.
        /// </summary>
        public long Id { get => id; }

        /// <summary>
        /// Gets or sets the user's e‑mail address.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the supplied address is not in a valid format.</exception>
        public string Email
        {
            get => email;
            set
            {
                email = IsValidEmail(value);
            }
        }

        /// <summary>
        /// Gets or sets the user's password.
        /// </summary>
        public string Password
        {
            get => password;
            private set
            {
                if (!IsValidPassword(value))
                {
                    Log.Error($"Critical error: Attempt to set invalid password {value}.");
                    throw new ArgumentException("not a valid password");
                }
                Log.Info($"User {email} set password successfully.");
                if (dto != null)
                    dto.Password = value; 
                password = value;
            }
        }

        /// <summary>
        /// Attempts to log the user in by validating the supplied password.
        /// </summary>
        /// <param name="password">Password to verify.</param>
        /// <returns><c>true</c> if the password matches; otherwise, <c>false</c>.</returns>
        public bool Login (string password)
        {
            return this.password.Equals(password);
        }

        private bool IsValidPassword(string password) 
        {
            if (password.Length < MIN_PASSWORD_LENGTH || password.Length > MAX_PASSWORD_LENGTH)
            {
                Log.Error($"Critical error: Creation of user failed, password {password} is invalid (length).");
                throw new ArgumentException($"Password must be between {MIN_PASSWORD_LENGTH} and {MAX_PASSWORD_LENGTH} characters long.");
            }
                

            bool upper = false, lower = false, digit = false;
            foreach (char c in password) 
            {
                if (char.IsUpper(c)) upper = true;
                if (char.IsLower(c)) lower = true;
                if (char.IsDigit(c)) digit = true;
                if (upper && lower && digit)
                    return true;
            }
            throw new ArgumentException("Password must contain at least one uppercase letter, one lowercase letter, and one digit.");
        }

        private string IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length < MIN_EMAIL_LENGTH || email.Length > MAX_EMAIL_LENGTH)
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (length).");
                throw new ArgumentException("Invalid email length.", nameof(email));
            }

            if (email.Contains(' '))
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (whitespace).");
                throw new ArgumentException("Email must not contain whitespace.", nameof(email));
            }
            
            if (email.Contains('\\'))
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (contains backslash).");
                throw new ArgumentException("Email must not contain a backslash (\\) character.", nameof(email));
            }

            // Disallow two consecutive dots anywhere in the address (e.g., "a..b@example.com").
            if (email.Contains(".."))
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (consecutive dots).");
                throw new ArgumentException("Email must not contain consecutive dots (..).", nameof(email));
            }

            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@') || at == email.Length - 1)
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid ('@' position).");
                throw new ArgumentException("Email must contain a single '@' in the correct position.", nameof(email));
            }

            string domain = email.Substring(at + 1);
            if (!domain.Contains('.'))
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (no domain part).");
                throw new ArgumentException("Domain must contain a '.' character.", nameof(email));
            }

            int dot = domain.IndexOf('.');

            if (dot <= 0 || dot == domain.Length - 1)
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (domain part).");
                throw new ArgumentException("Domain must contain a '.' in the correct position.", nameof(email));
            }
            string localPart = email.Substring(0, at);
            if (localPart[0] == '.' || localPart[localPart.Length - 1] == '.')
            {
                Log.Error($"Critical error: Creation of user failed, email {email} is invalid (local part).");
                throw new ArgumentException("Local part must not start or end with a '.' character.", nameof(email));
            }

            return email.ToLowerInvariant();
        }

        /// <summary>
        /// Changes the user's password, enforcing the same complexity rules used at registration.
        /// </summary>
        /// <param name="newPassword">The new password value.</param>
        /// <returns><c>true</c> if the password was changed; <c>false</c> if it failed validation.</returns>
        /// <exception cref="ArgumentException">Thrown when the new password is identical to the current one.</exception>
        public void ChangePassword (string newPassword)
        {
            if (newPassword.Equals(this.password))
            {
                Log.Error($"Critical error: Attempt to change password to the same value {newPassword}.");
                throw new ArgumentException("new password can't be the same as old one.");
            }
            Password = newPassword;
            Log.Info($"User {email} changed password successfully.");
        }
    }
}
