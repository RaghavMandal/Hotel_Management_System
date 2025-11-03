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


        if (!IsPostBack)
        {
            int No = 1;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select Max(No) as MaxId from Tables", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                No = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }

            TextBox1.Text = No.ToString(); 
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into Tables values(@i1,@i2,@i3)", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox3.Text);
           
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully table added')</script>");
                GridView2.DataBind();
                PageLoad();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unucessfully table added')</script>");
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
   
    protected void Button2_Click(object sender, EventArgs e)
    {

          SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("update Tables set Name=@i2,Place=@i3 where No=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox3.Text);
           
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully table updated')</script>");
                GridView2.DataBind();
                PageLoad();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully table updated')</script>");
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




    protected void Button3_Click(object sender, EventArgs e)
    {         
       
            int success = 0;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("delete from Tables where No=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            
           
            con.Open();
            success = cmd.ExecuteNonQuery();
            con.Close();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully table deleted')</script>");
                GridView2.DataBind();
                PageLoad();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully table deleted')</script>");
            }



        
        

    }
    protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox1.Text = GridView2.SelectedRow.Cells[1].Text.ToString();
        TextBox2.Text = GridView2.SelectedRow.Cells[2].Text.ToString();
        TextBox3.Text = GridView2.SelectedRow.Cells[3].Text.ToString();
    }

    public void ClearAll()
    {
        TextBox2.Text = "";
        TextBox3.Text = "";
      

    }

    protected void TextBox4_TextChanged(object sender, EventArgs e)
    {
        if (TextBox4.Text != "")
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
                SqlDataAdapter da = new SqlDataAdapter("Select * from Tables where Name like '%" + TextBox4.Text + "%'", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView2.DataSourceID = null;
                GridView2.DataSource = dt;
                GridView2.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }

        }
    }


    public void PageLoad()
    {
        int No = 1;
        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("select Max(No) as MaxId from Tables", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
        {
            No = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
        }
        else
        {

        }

        TextBox1.Text = No.ToString(); 

    }

}
    
