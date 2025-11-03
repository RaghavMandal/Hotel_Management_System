using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {


        if (Session["Name"] != null)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select Name from users where Name=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", Session["Name"].ToString());

            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                Label1.Text = dt.Rows[0]["Name"].ToString();
                Label2.Text = dt.Rows[0]["Name"].ToString();

            }


        }
        else
        {
            Response.Redirect("login.aspx");
        }

    }

 
}
