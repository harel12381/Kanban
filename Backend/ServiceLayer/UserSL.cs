using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserSL
    {
        private long id;
        private string email;
        public long Id { get => id; private set { id = value; } }
        public string Email { get=> email; set { email = value; } }
        
        //for Json deserialization
        public UserSL() { }

        internal UserSL(UserBL user) 
        {
            Id = user.Id;
            Email = user.Email;
        }
    }
}
