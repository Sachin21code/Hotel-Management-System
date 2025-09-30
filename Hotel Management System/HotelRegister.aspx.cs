using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication1
{
    public partial class HotelRegister : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string Name, RoomType, Amenities;
            Name=TextBox1.Text;
            RoomType=String.Empty;
            Amenities=String.Empty;

            if (RadioButton1.Checked == true)
            {
                RoomType=RadioButton1.Text;
            }
            else if(RadioButton2.Checked == true)
            {
                RoomType=RadioButton2.Text;
            }

            if(CheckBox1.Checked == true)
            {
                Amenities= Amenities+CheckBox1.Text;
            }
            if(CheckBox2.Checked == true)
            {
                Amenities = Amenities+CheckBox2.Text;
            }

            SqlConnection con = new SqlConnection("data source=DESKTOP-D63EPDO;database=Hotel Management;user id=sa;password=$Achin@21");
            con.Open();
            string query = "Insert into HotelRegister values(@Name,@RoomType,@Amenities)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@RoomType", RoomType);
            cmd.Parameters.AddWithValue("@Amenities", Amenities);

            cmd.ExecuteNonQuery();

            Label3.Text = "Data Inserted Successfully !!";

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("HotelDetails.aspx");
        }
    }
}