using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelManagement
{
    public partial class Userregistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string Username, Password;
            Username = TextBox1.Text;

            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=yes");
            con.Open();
            string query = "select Password from User_Details where Username=@Username";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", Username);
            object result = cmd.ExecuteScalar();
            con.Close();

            if (result != null) 
            {
                Password = result.ToString();

                if (Password == TextBox2.Text)
                {
                    Response.Redirect("Userdetails.aspx");
                }
                else
                {
                    Label9.Text = "Password is invalid";            
                 }
            }
            else
            {
                Label9.Text = "Username not found.";
            }
            TextBox1.Text = TextBox2.Text = "";
           
        }
    }
}