using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Service‑layer <strong>data‑transfer object</strong> (DTO) that represents a user when returned to
    /// clients. It contains only serializable fields—no business logic or passwords.
    /// </summary>
    public class UserSL
    {
        private long id;
        private string email;

        /// <summary>
        /// Numeric user identifier.
        /// </summary>
        public long Id { get => id; set { id = value; } }

        /// <summary>
        /// User's e‑mail address.
        /// </summary>
        public string Email { get=> email; set { email = value; } }


        
        /// <summary>
        /// Parameterless constructor required for JSON deserialization.
        /// </summary>
        public UserSL() { } //for Json deserialization

        /// <summary>
        /// Initializes a new <see cref="UserSL"/> from a business‑layer <see cref="UserBL"/> object.
        /// </summary>
        /// <param name="user">Source user.</param>
        internal UserSL(UserBL user) 
        {
            Id = user.Id;
            Email = user.Email;
        }
    }
}
