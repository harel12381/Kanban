using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting
{
    internal class AuthFacade
    {
        private Dictionary<long, bool> userStatus;

        public AuthFacade()
        {
            userStatus = new Dictionary<long, bool>();
        }

        public bool IsLoggedIn(long userId)
        {
            if (!userStatus.ContainsKey(userId)) // userId is not in the system
            {
                throw new InvalidOperationException("User does not exist in the system.");
            }
            return userStatus[userId];
        }

        public void Login(long userId)
        {
            bool loggedIn = false;
            try
            {
                loggedIn = userStatus[userId];
            }
            catch (KeyNotFoundException ex) // registration
            {
                userStatus[userId] = true;
            }
            if (loggedIn)
                throw new InvalidOperationException("user already logged in");
            userStatus[userId] = true;
        }

        public void Logout(long userId)
        { 
            if (!userStatus[userId]) // user is NOT logged in 
            {
                throw new InvalidOperationException("User must be logged in first!");
            }
            userStatus[userId] = false;
        }
    }
}
