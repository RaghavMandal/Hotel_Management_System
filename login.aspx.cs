using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Default2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
    }
    protected void Button1_Click(object sender, EventArgs e)
    {


        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");

        SqlDataAdapter da = new SqlDataAdapter("select * from users, Admin", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
             

            if (Session["Name"] != null)
            {
               
                SqlDataAdapter da2 = new SqlDataAdapter("select * from Users where Name=@i2 and Password=@i3", con);
                da2.SelectCommand.Parameters.AddWithValue("@i2", TextBox1.Text);
                da2.SelectCommand.Parameters.AddWithValue("@i3", TextBox2.Text);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                if (dt2.Rows.Count > 0)
                {
                    Response.Write("<script>alert('Login Successfully')</script>");
                    Session["Name"] = TextBox1.Text;
                    TextBox1.Text = "";
                    TextBox2.Text = "";



                    if (Session["Name"] != null)
                    {
                        Response.Redirect("Home.aspx");
                    }

                }
            }
            else  
            {


                SqlDataAdapter da1 = new SqlDataAdapter("select * from Admin where Name=@i2 and Password=@i3", con);
                da1.SelectCommand.Parameters.AddWithValue("@i2", TextBox1.Text);
                da1.SelectCommand.Parameters.AddWithValue("@i3", TextBox2.Text);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    Response.Write("<script>alert('Login Successfully')</script>");
                    Session["Name"] = TextBox1.Text;
                    TextBox1.Text = "";
                    TextBox2.Text = "";



                    if (Session["Name"] != null)
                    {
                        Response.Redirect("Admin.aspx");
                    }

                }



            }



    }
}