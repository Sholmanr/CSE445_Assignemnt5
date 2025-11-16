using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignemnt5_Web_App
{
    public partial class CookiesJar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(Request.Cookies != null)
            {
                FillInfo();
            }
        }

        protected void NameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        protected void EmailTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        protected void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        protected void submitButton_Click(object sender, EventArgs e)
        {
            // Stores the information in the text boxes into the userCookie
            HttpCookie userCookie = new HttpCookie("UserInfo");
            userCookie["Name"] = textName.Text;
            userCookie["Email"] = textEmail.Text;
            userCookie["Password"] = textPassword.Text; 
            userCookie.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Add(userCookie);
            
            loginVerification();

            textName.Text = "";
            textEmail.Text = "";
            textPassword.Text = "";

        }

        protected void ClearCookiesBtn_Click(object sender, EventArgs e)
        {
            Session.Clear(); // Clears the session
            Session.Abandon();

            if (Request.Cookies["UserInfo"] != null)
            {
                // Clears the cookies
                HttpCookie userCookie = new HttpCookie("UserInfo");
                userCookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(userCookie);
            }
                textName.Text = "";
                textEmail.Text = "";
                textPassword.Text = ""; 
        }

        protected void DisplayCookiesInfo()
        {
            if (Request.Cookies["UserInfo"] != null)
            {
                HttpCookie cookie = Request.Cookies["UserInfo"];
                cookiesInfo.Text += $"Name: {cookie["Name"]}<br/>" +
                $"Email: {cookie["Email"]}<br/>" 
                + $"Password: {cookie["Password"]}<br/>";
            }
        }

        protected void FillInfo()
        {

            if (Request.Cookies["UserInfo"] != null)
            {
                // Checks if each of the cookies has a value and if it does fills the textboxes with the values
                HttpCookie cookie = Request.Cookies["UserInfo"];
                if (!string.IsNullOrEmpty(cookie["Name"]))
                {
                    textName.Text = $"{cookie["Name"]}";
                }
                if (!string.IsNullOrEmpty(cookie["Email"]))
                {
                    textEmail.Text = $"{cookie["Email"]}";
                }
                if (!string.IsNullOrEmpty(cookie["Password"]))
                {
                    textPassword.Text = $"{cookie["Password"]}";
                }
            }
        }

        protected void displayCookies_Click(object sender, EventArgs e)
        {
            DisplayCookiesInfo(); // Displays the information stored in the cookies
        }

        protected void loginVerification()
        {
            try
            {
                // Creates a reference to the service
                ServiceReference1.Service1Client loginService = new ServiceReference1.Service1Client();
                int result = loginService.VerifyLogin(textName.Text, textPassword.Text); // Calls the service and uses the loginService

                // Fills text for loginStatus label depeding on what the result of the service call is 
                switch(result)
                {
                    case 1:
                        loginStatus.Text = "You have successfully logged in!";
                        break;
                    case 2:
                        loginStatus.Text = "Username is incorrect"; 
                        break;
                    case 3:
                        loginStatus.Text = "Password is incorrect";
                        break;
                }
            }
            catch (Exception ex) { 
               
            }

        }
       
    }
}