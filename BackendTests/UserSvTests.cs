using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace BackendTests
{
    internal class UserSvTests
    {
        public static string TestRegister(UserService us, string email, string password)
        {
            string jsonRes = us.Register(email, password);
            Response<UserSL> res = JsonSerializer.Deserialize <Response<UserSL>>(jsonRes);
            if (res.errorMsg != null)
                return $"Registration with the email:{email} and the password:{password} Failed with return value:{res.returnVal}";
            else
                return $"Registration with the email:{email} and the password:{password} Succeeded with return value:{res.returnVal}";
        }

        public static string TestLogin(UserService us, string email, string password)
        {
            string jsonRes = us.Login(email, password);
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(jsonRes);
            if (res.errorMsg != null)
                return $"Login with the email:{email} and the password:{password} Failed with return value:{res.returnVal}";
            else
                return $"Login with the email:{email} and the password:{password} Succeeded with return value:{res.returnVal}";
        }

        public static string TestLogout(UserService us, long uid)
        {
            string jsonRes = us.Logout(uid);
            Response<Boolean> res = JsonSerializer.Deserialize<Response<Boolean>>(jsonRes);
            if (res.errorMsg != null)
                return $"Logout with the uid:{uid} Failed with return value:{res.returnVal}";
            else
                return $"Logout with the uid:{uid} Succeeded with return value:{res.returnVal}";

        }

    }
}
