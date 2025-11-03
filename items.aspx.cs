using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;


public partial class items : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

                   
                  
        if (!IsPostBack)
        {
            int Code = 1;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select Max(Code) as MaxId from Items", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                Code = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }

            TextBox1.Text = Code.ToString(); 
        }

        

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into Items values(@i1,@i2,@i3,@i4,@i5)", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i4", TextBox4.Text);
            cmd.Parameters.AddWithValue("@i5", TextBox5.Text);
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {           
                Response.Write("<script>alert('Sucessfully item added')</script>");
                GridView1.DataBind();
                pageload();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully item added')</script>");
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
            SqlCommand cmd = new SqlCommand("update Items set Name=@i2,Category=@i3,Stock=@i4,Price=@i5 where Code=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i4", TextBox4.Text);
            cmd.Parameters.AddWithValue("@i5", TextBox5.Text);
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully item updated')</script>");
                GridView1.DataBind();
                pageload();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully item updated')</script>");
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
        SqlCommand cmd = new SqlCommand("delete from Items where Code=@i1", con);
        cmd.Parameters.AddWithValue("@i1", TextBox1.Text);


        con.Open();
        success = cmd.ExecuteNonQuery();
        con.Close();

        if (success > 0)
        {
            Response.Write("<script>alert('Sucessfully item deleted')</script>");
            GridView1.DataBind();
            pageload();
            ClearAll();
        }
        else
        {
            Response.Write("<script>alert('Unsucessfully item deleted')</script>");
        }

    }

    protected void GridView1_SelectedIndexChanged1(object sender, EventArgs e)
    {

        TextBox1.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
        DropDownList1.Text = GridView1.SelectedRow.Cells[2].Text.ToString();
        TextBox2.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
        TextBox4.Text = GridView1.SelectedRow.Cells[4].Text.ToString();
        TextBox5.Text = GridView1.SelectedRow.Cells[5].Text.ToString();

    }


    protected void TextBox6_TextChanged(object sender, EventArgs e)
    {
        if (TextBox6.Text != "")
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
                SqlDataAdapter da = new SqlDataAdapter("Select * from Items where Name like '%" + TextBox6.Text + "%'", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSourceID = null;
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }

        }
    }



    public void pageload()
    {
        int Code = 1;
        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("select Max(Code) as MaxId from Items", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
        {
            Code = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
        }
        else
        {

        }

        TextBox1.Text = Code.ToString(); 
       
    }

   

    public void ClearAll()
    {
        //  TextBox1.Text = "";
        TextBox2.Text = "";
        DropDownList1.SelectedIndex = 0;
        TextBox4.Text = "";
        TextBox5.Text = "";
    }
   
}