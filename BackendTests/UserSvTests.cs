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
            if (res.ErrorMessage != null)
                return $"FAIL - Registration with the email:{email} and the password:{password} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - Registration with the email:{email} and the password:{password} Succeeded with return value:{res.ReturnValue}";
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
            if (res.ErrorMessage != null)
                return $"FAIL - Login with the email:{email} and the password:{password} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - Login with the email:{email} and the password:{password} Succeeded with return value:{res.ReturnValue}";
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
            if (res.ErrorMessage != null)
                return $"FAIL - Logout with the uid:{mail} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - Logout with the uid:{mail} Succeeded with return value:{res.ReturnValue}";
        }








        /// <summary>
        /// test valid registration
        /// </summary>
        /// <param name="us"> A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string ValidRegisration(UserService us) 
        {
            return TestRegister(us, "ValidRegisration@email.com", "ImValidPass123");
        }

        /// <summary>
        /// test invalid password registration
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string InvalidRegisration(UserService us) 
        {
            return TestRegister(us, "InvalidRegisration@email.com", "invalid").Contains("Failed")? "SUCCESS - InvalidRegisration Test Succeeded with a fail response" : "FAIL - InvalidRegisration Test Failed, succeeded when it should've failed";
        }

        /// <summary>
        /// test repeating registration with same email
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string RepeatingRegisration(UserService us) 
        {
            string firstReg = TestRegister(us, "RepeatingRegisration@email.com", "ImValidPass123");
            if (firstReg.Contains("Failed"))
                return "RepeatingRegisration Test Failed, first registration failed";
            return TestRegister(us, "RepeatingRegisration@email.com", "ImValidPass123").Contains("Failed")? "SUCCESS - RepeatingRegisration Test Succeeded with a fail message" : "FAIL - RepeatingRegisration Test Failed with a success message";
        }

        /// <summary>
        /// test repeating registrations with another password (test unique email)
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string UniqueEmailRegistration(UserService us) 
        {
            TestRegister(us, "UniqueEmailRegistration@email.com", "ImValidPass123");
            return TestRegister(us, "UniqueEmailRegistration@email.com", "ImValidPass987").Contains("Failed")? "SUCCESS - UniqueEmailRegistration Test Succeeded with a fail message" : "FAIL - UniqueEmailRegistration Test Failed with a success message";
        }

        /// <summary>
        /// test logout functionality when everything should 
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string LogoutSucessfull(UserService us) 
        {
            //a valid login (getting a certain UserSL)

            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("LogoutSucessfull@email.com", "ImValidPass123"));
            if (res.ErrorMessage != null)
                //Exception if the UserSL constactor faild
                return $"Error in LogoutSucessfull in Creation of UserSL with arttibutes \"LogoutSucessfull@email.com\", \"ImValidPass123\". with error message: {res.ErrorMessage}";
            
            return TestLogout(us, res.ReturnValue.Email);
            
        }

        /// <summary>
        /// test logout functionality when everything should 
        /// </summary>
        /// <param name="us">A UserService instance</param>
        /// <returns>Succes/Fail message as string</returns>
        public static string LogoutUnsucessfull(UserService us) 
        {
            //a valid login (getting a certain UserSL
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("LogoutUnsucessfull@email.com", "ImValidPass123"));
            if (res.ErrorMessage != null)
                //Exception if the UserSL constactor faild
                return $"Error in LogoutUnsucessfull in Creation of UserSL with arttibutes \"LogoutUnsucessfull@email.com\", \"ImValidPass123\". with error message: {res.ErrorMessage}";
            if (TestLogout(us, res.ReturnValue.Email).Contains("Failed"))
                return $"LoginSuccessfull internal logout proccess faild";
            
            if (TestLogout(us, res.ReturnValue.Email).Contains("Failed"))
                return $"SUCCESS - LogoutUnsucessfull succeeded: Failed Sucessfully after logging out twice";
            else
                return $"FAIL - LogoutUnsucessfull FAIL: succeeded even though it should have failed";
        }

        public static string LoginSuccessfull(UserService us) 
        {
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("LoginSuccessfull@email.com", "ImValidPass123"));
            if (res.ErrorMessage != null)
                //Exception if the UserSL constactor faild
                return $"Error in LoginSuccessfull in Creation of UserSL with arttibutes \"LoginSuccessfull@email.com\", \"ImValidPass123\". with error message: {res.ErrorMessage}";
            string logout = TestLogout(us, res.ReturnValue.Email);
            if (logout.Contains("Failed"))
                return $"LoginSuccessfull logout attempt faild with internal error message: {logout}";
            return TestLogin(us,res.ReturnValue.Email, "ImValidPass123");
        }
        public static string LoginUnsuccessfull(UserService us) 
        {
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("LoginUnsuccessfull@email.com", "ImValidPass123"));
            if (res.ErrorMessage != null)
                //Exception if the UserSL constactor faild
                return $"Error in LoginUnsuccessfull in Creation of UserSL with arttibutes \"LoginUnsuccessfull@email.com\", \"ImValidPass123\". with error message: {res.ErrorMessage}";
            string logout = TestLogout(us, res.ReturnValue.Email);
            if (logout.Contains("Failed"))
                return $"LoginUnsuccessfull logout attempt faild with internal error message: {logout}";
            string login = TestLogin(us, res.ReturnValue.Email, "ImValidPass987");
            if (login.Contains("Failed"))
                return $"SUCCESS - LoginUnsuccessfull succeeded: failed as should when trying to log in with different password";
            else
                return $"FAIL - LoginUnsuccessfull FAILED: logged in successfuly even though the password is incorrect";
        }

    }
}
