using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.ServiceModel.Web;
using System.Text;
using System.Web.UI.WebControls;

namespace Assignment5_WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        string correctUsername = "test";
        string correctPassword = "test123";
        public int VerifyLogin(string username, string password)
        {
            //Compares the input username to the correct username
            if(username == correctUsername)
            {
                // If the username was correct compares the input password to the correct password 
                if(password == correctPassword)
                {
                    return 1; // Returns 1 if both the username and the password are correct
                }
                // Returns 3 if the username is correct but the password is not
                else { return 3; }
            }
            return 2; // Returns 2 if the username is not correct 
        }

        public bool VerifyCaptcha(string validCaptcha, string enteredString)
        {
            // Compares the input captcha text to the valid captcha text and returns true if they match
            if(validCaptcha == enteredString)
            {
                return true;
            }
            return false;
        }
    }

}
