using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace HotelManagement
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string Firstname = TextBox1.Text, Lastname = TextBox2.Text, Username = TextBox3.Text, Password = TextBox4.Text, Confipwd = TextBox5.Text, Email = TextBox6.Text, Phone = TextBox7.Text, Address = TextBox8.Text, Age = TextBox9.Text;
            string Gender = "";
            if (RadioButton1.Checked)
                Gender = "Male";
            else if (RadioButton2.Checked)
                Gender = "Female";
            else if (RadioButton3.Checked)
                Gender = "Others";
            string Languages = "";
            if (CheckBox1.Checked)
                Languages += "Telugu,";
            if (CheckBox2.Checked)
                Languages += "Hindi,";
            if (CheckBox3.Checked)
                Languages += "English";
            if (CheckBox4.Checked)
                Languages += "Tamil";
            if (CheckBox5.Checked)
                Languages += "Kannada";
            string Country = DropDownList1.SelectedValue;
            SqlConnection con = new SqlConnection("Data source=NARESH\\INSTANCE2022;database=HotelDb;integrated security=True;");
            con.Open();
            string query = "insert into User_Details values(@Firstname,@Lastname,@Username,@Gender,@Password,@Confipwd,@Email,@Phone,@Address,@Age,@Languages,@Country)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Firstname", Firstname);
            cmd.Parameters.AddWithValue("@Lastname",Lastname);
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Password",Password);
            cmd.Parameters.AddWithValue("@Confipwd", Confipwd);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Age", Age);
            cmd.Parameters.AddWithValue("@Languages", Languages);
            cmd.Parameters.AddWithValue("@Country", Country);
            cmd.ExecuteNonQuery();
            con.Close();
            TextBox1.Text = TextBox2.Text = TextBox3.Text = TextBox5.Text = TextBox6.Text=TextBox7.Text = TextBox8.Text = TextBox9.Text = "";
            RadioButton1.Checked = RadioButton2.Checked = RadioButton3.Checked = CheckBox1.Checked = CheckBox2.Checked = CheckBox3.Checked = CheckBox4.Checked = CheckBox5.Checked = false;
           Response.Redirect("Sucess.aspx");
        }
    }
}