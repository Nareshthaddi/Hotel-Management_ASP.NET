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
    public partial class Hoteldetails : System.Web.UI.Page
    {  
        private void Getdata()
        {
            
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            string query = "Select*from Hotel_Details ";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();

           
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               Getdata();
                
            }
            var response = Session["Username"];
           
            if (Session["Username"] != null)
            {
                Label4.Text = Session["Username"].ToString();
            }
            else
            {
                Label4.Text = "Welcome 🤝 Guest";
            }


        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow rows = GridView1.Rows[e.RowIndex];
            var Username = (Label)rows.FindControl("Label1");
           
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            con.Open();
            string query = "DELETE FROM Hotel_Details WHERE Username=@Username";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", Username.Text);
           
            cmd.ExecuteNonQuery();
            con.Close();
            Getdata();

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex=e.NewEditIndex;
            Getdata();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow rows= GridView1.Rows[e.RowIndex];
            var Username = (Label)rows.FindControl("TextBox1");
            var Roomtype = (TextBox)rows.FindControl("TextBox2");
            var Amenties = (TextBox)rows.FindControl("TextBox3");
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            con.Open();
            string query = "update Hotel_Details set Username=@Username,Roomtype=@Roomtype,Amenties=@Amenties where Username=@Username";
            SqlCommand cmd= new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", Username.Text);
            cmd.Parameters.AddWithValue("@Roomtype", Roomtype.Text);
            cmd.Parameters.AddWithValue("@Amenties", Amenties.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            GridView1.EditIndex = -1;
            Getdata();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex= -1;
            Getdata();
        }
       
    }
}