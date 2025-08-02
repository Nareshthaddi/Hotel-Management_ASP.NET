using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelManagement
{
    public partial class Hotelregistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string Username = TextBox1.Text;
            string Roomtype = "";
            if (RadioButton1.Checked)
            {
                Roomtype = "Delux";
            }
            else if (RadioButton2.Checked)
            {
                Roomtype = "Ordinary";
            }
            string Amenties = "";
            if (CheckBox1.Checked)
            {
                Amenties += "AC,";
            }
            if (CheckBox2.Checked)
            {
                Amenties += "Computer";
            }
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=yes");
            con.Open();
            string query = "Insert into Hotel_Details values(@Username,@Roomtype,@Amenties)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Roomtype", Roomtype);
            cmd.Parameters.AddWithValue("@Amenties", Amenties);
            cmd.ExecuteNonQuery();
            con.Close();
            Session["Username"] = "Welcome " +TextBox1.Text+" Thanks for Booking" ;
            Response.Redirect("Hoteldetails.aspx");
        }   
    }
}