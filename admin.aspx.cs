using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

           if (!IsPostBack)
        {
            int count = 0;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select count(Name) from users", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Label1.Text = dt.Rows[0][count].ToString();
            }

           
            SqlDataAdapter da1 = new SqlDataAdapter("select count(Code) from Items", con);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                Label2.Text = dt1.Rows[0][count].ToString();
            }


            SqlDataAdapter da2 = new SqlDataAdapter("select count(No) from Tables", con);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            if (dt2.Rows.Count > 0)
            {
                Label3.Text = dt2.Rows[0][count].ToString();
            }


            SqlDataAdapter da3 = new SqlDataAdapter("select count(Id) from Bill", con);
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            if (dt3.Rows.Count > 0)
            {
                Label4.Text = dt3.Rows[0][count].ToString();
            }
           

        }    

    }
    

    }
