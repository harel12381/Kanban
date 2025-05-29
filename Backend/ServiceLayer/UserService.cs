using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.User;
using log4net;
using System.Reflection;
namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Service‑layer wrapper that exposes user‑related operations (register, login, logout, ID lookup)
    /// to higher application tiers. It delegates business logic to <see cref="UserFacade"/> and
    /// serializes results into the standard <see cref="Response{T}"/> envelope.
    /// </summary>
    public class UserService
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly UserFacade userFacade;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="userFacade">Shared <see cref="UserFacade"/> that performs business logic.</param>
        internal UserService(UserFacade userFacade)
        {
            this.userFacade = userFacade;
            Log.Info("UserService initilized");
        }

        /// <summary>
        /// Registers a new user and returns a DTO of the created account.
        /// </summary>
        /// <param name="email">Desired e‑mail address.</param>
        /// <param name="pass">Desired password.</param>
        /// <returns>JSON response containing a <see cref="UserSL"/> DTO or an error message.</returns>
        public string Register(string email, string pass) 
        {
            UserSL newUser;
            try
            {
                newUser = new UserSL(userFacade.Register(email, pass));
            }
            catch (Exception ex)
            {
                Log.Error($"Critical error: Failed to Register the following user into the system. Email: {email}, passworrd{pass}. Error message: {ex.Message}.");
                return JsonSerializer.Serialize(new Response<UserSL>(ex.Message));
            }
            Log.Info($"Successfully Registered user to the system, with credentials: email: {email}, passworrd{pass}.");
            return JsonSerializer.Serialize(new Response<UserSL>(newUser));
        }

        /// <summary>
        /// Logs an existing user in.
        /// </summary>
        /// <param name="email">User e‑mail address.</param>
        /// <param name="pass">Password.</param>
        /// <returns>JSON response containing the logged‑in user DTO or an error.</returns>
        public string Login(string email, string pass)
        {
            UserSL user;
            try
            {
                user = new UserSL(userFacade.Login(email, pass));
            }
            catch (Exception ex)
            {
                Log.Error($"Critical error: Failed to Login the following user into the system. Email: {email}, passworrd{pass}. Error message: {ex.Message}.");
                return JsonSerializer.Serialize(new Response<UserSL>(ex.Message));
            }
            Log.Info($"Successfully Login user to the system, with credentials: email: {email}, passworrd{pass}.");
            return JsonSerializer.Serialize(new Response<UserSL>(user));
           
        }

        /// <summary>
        /// Logs out a currently logged‑in user.
        /// </summary>
        /// <param name="email">User e‑mail address.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string Logout(string email) 
        {
            try
            {
                userFacade.Logout(email);
            }
            catch (Exception ex)
            {
                Log.Error($"Critical error: Failed to Logout the following user into the system. Email: {email}. Error message: {ex.Message}.");
                return JsonSerializer.Serialize(new Response<object>(ex.Message));
            }
            Log.Info($"Successfully Logout user to the system, with email: {email}.");
            return JsonSerializer.Serialize(new Response<object>());
        }

        /// <summary>
        /// Retrieves the numeric ID of a user by e‑mail.
        /// </summary>
        /// <param name="email">User e‑mail address.</param>
        /// <returns>JSON response containing the user ID or error.</returns>
        public string GetUserId(string email)
        {
            long id;
            try
            {
                id = userFacade.GetUserId(email);
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<long>(ex.Message));
            }
            return JsonSerializer.Serialize (new Response<long>(id));
        }
    }
}
