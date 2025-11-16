using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignemnt5_Web_App
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void captchaVerifyBtn_Click(object sender, EventArgs e)
        {

        }

        protected void textCaptcha_TextChanged(object sender, EventArgs e)
        {
            ServiceReference1.Service1Client client = new ServiceReference1.Service1Client();
            bool captchaResult = client.VerifyCaptcha(Session["CaptchaCode"].ToString(), textCaptcha.Text);
            client.Close();

            if (captchaResult)
            {
                captchaStatus.Text = "That is correct!";
            }
            else
            {
                captchaStatus.Text = "That is incorrect"; 
            }
        }
    }
}