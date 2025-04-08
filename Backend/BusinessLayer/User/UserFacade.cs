using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    internal class UserFacade
    {
        private Dictionary<string, UserBL> users;
        private object authFac;
        public UserFacade(object authFac) 
        {
            this.authFac = authFac;
        }
        
        public UserBL Login(string email, string password)
        {
            return null;
        }
        public UserBL Register(string email, string password) 
        {
            return null;
        }
        public bool logout(long id) 
        {
            return false;
        }
    }
}
