using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelManagement
{
    public partial class Userdetails : System.Web.UI.Page
    {

        private void Getdata()
        {
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            string query = "Select*from User_Details";
            SqlCommand cmd=new SqlCommand(query, con);
            SqlDataAdapter da=new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                Getdata();
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow rows = GridView1.Rows[e.RowIndex];
            var Username = (Label)rows.FindControl("label3");
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            con.Open();
            string query = "delete from User_Details where Username=@Username";
            SqlCommand cmd=new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username",Username.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Getdata();
        }
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Getdata();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow rows = GridView1.Rows[e.RowIndex];
            
            var First_name = (TextBox)rows.FindControl("TextBox1");
            var Last_name = (TextBox)rows.FindControl("TextBox2");
            var Username = (Label)rows.FindControl("TextBox3");
            var Gender = (TextBox)rows.FindControl("TextBox4");
            var Password = (TextBox)rows.FindControl("TextBox5");
            var Confipwd = (TextBox)rows.FindControl("TextBox6");
            var Email = (TextBox)rows.FindControl("TextBox7");
            var Phone = (TextBox)rows.FindControl("TextBox8");
            var Address = (TextBox)rows.FindControl("TextBox9");
            var Age = (TextBox)rows.FindControl("TextBox10");
            var Language = (TextBox)rows.FindControl("TextBox11");
            var Country = (TextBox)rows.FindControl("TextBox12");
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            con.Open();
            string query = "update User_Details set First_name=@First_name,Last_name=@Last_name,Username=@Username,Gender=@Gender,Password=@Password,Confipwd=@Confipwd,Email=@Email,Phone=@Phone,Address=@Address,Age=@Age,Language=@Language,Country=@Country WHERE Username=@Username";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@First_name",First_name.Text);
            cmd.Parameters.AddWithValue("@Last_name",Last_name.Text);
            cmd.Parameters.AddWithValue("@Username", Username.Text);
            cmd.Parameters.AddWithValue("@Gender", Gender.Text);
            cmd.Parameters.AddWithValue("@Password", Password.Text);
            cmd.Parameters.AddWithValue("@Confipwd", Confipwd.Text);
            cmd.Parameters.AddWithValue("@Email", Email.Text);
            cmd.Parameters.AddWithValue("@Phone", Phone.Text);
            cmd.Parameters.AddWithValue("@Address", Address.Text);
            cmd.Parameters.AddWithValue("@Age", Age.Text);
            cmd.Parameters.AddWithValue("@Language", Language.Text);
            cmd.Parameters.AddWithValue("@Country", Country.Text);
          
            cmd.ExecuteNonQuery();
            con.Close();
            GridView1.EditIndex = -1;
            Getdata();

        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex= -1;
            Getdata() ;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Hotelregistration.aspx");
        }
    }
}