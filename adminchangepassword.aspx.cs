using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class changepassword : System.Web.UI.Page
{


    SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");

    protected void Page_Load(object sender, EventArgs e)
    {
            
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

       
        if(Session["Name"]!=null)
        {
            txtName.Text = Session["Name"].ToString();
        }
        else
        {
            Response.Redirect("login.aspx"); 
        }

    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            int s = 0;
            SqlCommand cmd = new SqlCommand("update Admin set Password=@i1 where Name=@i2 and Password=@i3", con);
            cmd.Parameters.AddWithValue("@i1", TextBox3.Text);
            cmd.Parameters.AddWithValue("@i2", txtName.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox1.Text);
            con.Open();
            s = cmd.ExecuteNonQuery();

            if (s > 0)
            {
                Response.Write("<Script>alert('Password Changed')</Script>");
            }
            else
            {
                Response.Write("<Script>alert('Please enter correct current Password')</Script>");
            }

        }
        catch (Exception ex)
        {

            Response.Write(ex.Message.ToString());
        }
        finally
        {
            con.Close();
        }

    }

   
   
}