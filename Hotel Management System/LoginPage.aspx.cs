using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class LoginPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(Button1.Enabled==true)
            {
                Response.Redirect("UserRegister.aspx");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string Username;
            string Password;

            Username=TextBox1.Text;
            Password=TextBox2.Text;

            if(Username=="Sachin21" && int.Parse(Password)==123)
            {
                Response.Redirect("UserDetails.aspx");
            }
            else
            {
                Label2.Text = "Invalid Crediential !!";
            }
        }
    }
}