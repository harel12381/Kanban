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
        static string mail = "me@me.com";
        static string validPW = "imYourPass123";
        static string validPW2 = "imYourPass987";

        static string invalidPW = "test";
        static string wrongPW = "imNotYourPass123";

        /// <summary>
        /// A func that test if a register failed or succedded
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="email">string of email</param>
        /// <param name="password">string of password</param>
        /// <returns>Succes/Fail message as string</returns>
        private static string TestRegister(UserService us, string email, string password)
        {
            string jsonRes = us.Register(email, password);
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(jsonRes);
            if (res.errorMsg != null)
                return $"Registration with the email:{email} and the password:{password} Failed with error message: {res.errorMsg} ,return value:{res.returnVal}";
            else
                return $"Registration with the email:{email} and the password:{password} Succeeded with return value:{res.returnVal}";
        }

        /// <summary>
        /// A func that test if a login failed or succedded
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="email">string of email</param>
        /// <param name="password">string of password</param>
        /// <returns>Succes/Fail message as string</returns>
        private static string TestLogin(UserService us, string email, string password)
        {
            string jsonRes = us.Login(email, password);
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(jsonRes);
            if (res.errorMsg != null)
                return $"Login with the email:{email} and the password:{password} Failed with error message: {res.errorMsg} ,return value:{res.returnVal}";
            else
                return $"Login with the email:{email} and the password:{password} Succeeded with return value:{res.returnVal}";
        }
        /// <summary>
        /// A func that test if a logout failed or succedded
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="mail">long: user email</param>
        /// <returns>Succes/Fail message as string </returns>
        private static string TestLogout(UserService us, string mail)
        {
            string jsonRes = us.Logout(mail);
            Response<object> res = JsonSerializer.Deserialize<Response<object>>(jsonRes);
            if (res.errorMsg != null)
                return $"Logout with the uid:{mail} Failed with error message: {res.errorMsg} ,return value:{res.returnVal}";
            else
                return $"Logout with the uid:{mail} Succeeded with return value:{res.returnVal}";
        }





        /// <summary>
        /// test valid registration
        /// </summary>
        /// <param name="us"> A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string ValidRegisration(UserService us) 
        {
            return TestRegister(us, mail, validPW);
        }

        /// <summary>
        /// test invalid password registration
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string InvalidRegisration(UserService us) 
        {
            return TestRegister(us, mail, invalidPW);
        }

        /// <summary>
        /// test repeating registration with same email
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string RepeatingRegisration(UserService us) 
        {
            TestRegister(us, mail, validPW);
            return TestRegister(us, mail, validPW);
        }

        /// <summary>
        /// test repeating registrations with another password (test unique email)
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string UniqueEmailRegistration(UserService us) 
        {
            TestRegister(us, mail, validPW);
            return TestRegister(us, mail, validPW2);
        }

        /// <summary>
        /// test logout functionality when everything should 
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string LogoutSucessfull(UserService us) 
        {
            //a valid login (getting a certain UserSL)

            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(us.Register(mail, validPW));
            if (res.errorMsg != null)
                //Exception if the UserSL constactor faild
                return $"Error in LogoutSucessfull in Creation of UserSL with arttibutes {mail}, {validPW}. with error message: {res.errorMsg}";
            
            return TestLogout(us, res.returnVal.Email);
            
        }

        /// <summary>
        /// test logout functionality when everything should 
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string LogoutUnsucessfull(UserService us) 
        {
            //a valid login (getting a certain UserSL)

            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(us.Register(mail, validPW));
            if (res.errorMsg != null)
                //Exception if the UserSL constactor faild
                return $"Error in LogoutUnsucessfull in Creation of UserSL with arttibutes {mail}, {validPW}. with error message: {res.errorMsg}";
            TestLogout(us, res.returnVal.Email);
            return "SHOULD FAIL: " + TestLogout(us, res.returnVal.Email);
            
        }

    }
}
