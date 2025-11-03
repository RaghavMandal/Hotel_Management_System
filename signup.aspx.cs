using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into Users values(@i2,@i4,@i5,@i6)", con);
            cmd.Parameters.AddWithValue("@i2", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i4", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i5", TextBox4.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox5.Text);

            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully Registerd')</script>");
                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox3.Text = "";
                TextBox4.Text = "";
                TextBox5.Text = "";

            }
            else
            {
                Response.Write("<script>alert('Not Sucessfully Registerd')</script>");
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