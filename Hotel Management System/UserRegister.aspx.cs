using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class UserRegister : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if(Button2.Enabled==true)
            {
                Response.Redirect("loginPage.aspx");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int Age;
            long Phone;
            string FirstName, LastName, Username,Gender, Password, Cpwd, Email, Address,Language,Country;

            FirstName = TextBox2.Text;
            LastName = TextBox3.Text;
            Username = TextBox9.Text;
            Gender = String.Empty;
            Password = TextBox4.Text;
            Cpwd = TextBox5.Text;
            Email = TextBox6.Text;
            Phone = Int64.Parse(TextBox7.Text);
            Address = TextBox10.Text;
            Age = int.Parse(TextBox8.Text);
            Language = string.Empty;
            Country = string.Empty;

            if(RadioButton1.Checked==true)
            {
                Gender = RadioButton1.Text;
            }
            else if(RadioButton2.Checked==true)
            {
                Gender = RadioButton2.Text;
            }
            else if (RadioButton3.Checked == true)
            {
                Gender= RadioButton3.Text;
            }

            if(CheckBox1.Checked==true)
            {
                Language = Language + CheckBox1.Text;
            }
            if (CheckBox2.Checked==true)
            {
                Language= Language + CheckBox2.Text;
            }
            if(CheckBox3.Checked==true)
            {
                Language=Language + CheckBox3.Text;
            }

            Country = DropDownList1.SelectedValue;

            SqlConnection con = new SqlConnection("data source=DESKTOP-D63EPDO;database=Hotel Management;user id=sa;password=$Achin@21");

            con.Open();

            String query = "Insert into UserRegistration values(@FirstName,@LastName,@Username,@Gender,@Password,@Cpwd,@Email,@Phone,@Address,@Age,@Language,@Country)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName",  LastName);
            cmd.Parameters.AddWithValue("@Username",  Username);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@Cpwd", Cpwd);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Age", Age);
            cmd.Parameters.AddWithValue("@Language", Language);
            cmd.Parameters.AddWithValue("@Country", Country);

            cmd.ExecuteNonQuery();

            Label15.Text = "Data Inserted Successfully";


        }
    }
}