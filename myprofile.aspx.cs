using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class myprofile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
            if (Session["Name"] != null)
            {
                if (!IsPostBack)
                {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
                SqlDataAdapter da = new SqlDataAdapter("select Name,Email,Password,contactNo from users where Name=@i1", con);
                da.SelectCommand.Parameters.AddWithValue("@i1", Session["Name"].ToString());

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    TextBox1.Text = dt.Rows[0]["Name"].ToString();
                    TextBox2.Text = dt.Rows[0]["Email"].ToString();
                    TextBox3.Text = dt.Rows[0]["Password"].ToString();
                    TextBox4.Text = dt.Rows[0]["ContactNo"].ToString();

                }
                
            }

        }
        else
        {
            Response.Redirect("login.aspx");
        }

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("update users set Email=@i2,ContactNo=@i3 where Name=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox4.Text);


            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully updated details.')</script>");
                              
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully updated details.')</script>");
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