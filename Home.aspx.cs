using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Home : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            fillGrid();

            int count = 0;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select count(Code) from Items", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Label1.Text = dt.Rows[0][count].ToString();
            }

           
            SqlDataAdapter da1 = new SqlDataAdapter("select count(InwardNo) from Inward", con);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                Label2.Text = dt1.Rows[0][count].ToString();
            }


            SqlDataAdapter da2 = new SqlDataAdapter("select count(Id) from Bill", con);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            if (dt2.Rows.Count > 0)
            {
                Label3.Text = dt2.Rows[0][count].ToString();
            }


            SqlDataAdapter da3 = new SqlDataAdapter("select t1.Date,isnull(sum(t2.Total),0) as Date from Bill t1  left join Bill1 t2 on t1.Id=t2.Id where t1.Date=@i1 group by t1.Date", con);
            da3.SelectCommand.Parameters.AddWithValue("@i1", System.DateTime.Now.Date.ToString("yyyy-MM-dd"));
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            if (dt3.Rows.Count > 0 && dt3.Rows[0][count].ToString()!="")
            {
                Label4.Text = dt3.Rows[0][1].ToString();
            }
            else        
            {
                Label4.Text = "0";
            }


        }    

    }


    public void fillGrid()
    {
        try
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Columns.Count == 2)
            {
                Label5.Text = "Not Available";
            }
            else 
            {
                Label5.Text = "Available";
            }


            SqlDataAdapter da1 = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            if (dt1.Columns.Count == 2)
            {
                Label6.Text = "Not Available";
            }
            else
            {
                Label6.Text = "Available";
            }



            SqlDataAdapter da2 = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            if (dt2.Columns.Count == 3)
            {
                Label7.Text = "Not Available";
            }
            else
            {
                Label7.Text = "Available";
            }



            SqlDataAdapter da3 = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            if (dt3.Columns.Count == 4)
            {
                Label8.Text = "Not Available";
            }
            else
            {
                Label8.Text = "Available";
            }


            SqlDataAdapter da4 = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt4 = new DataTable();
            da4.Fill(dt4);
            if (dt4.Columns.Count == 5)
            {
                Label9.Text = "Not Available";
            }
            else
            {
                Label9.Text = "Available";
            }

            SqlDataAdapter da5 = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt5 = new DataTable();
            da5.Fill(dt5);
            if (dt5.Columns.Count == 6)
            {
                Label10.Text = "Not Available";
            }
            else
            {
                Label10.Text = "Available";
            }


            SqlDataAdapter da6 = new SqlDataAdapter("select distinct(TableNo) from orders", con);
            DataTable dt6 = new DataTable();
            da6.Fill(dt6);
            if (dt6.Columns.Count == 7)
            {
                Label11.Text = "Not Available";
            }
            else
            {
                Label11.Text = "Available";
            }


        }
        catch (Exception ex)
        {
            Response.Write(ex.Message.ToString());
        }

    }

   
}