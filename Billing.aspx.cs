using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

public partial class Billing : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        TextBox2.Text = DateTime.Now.ToString("yyyy-MM-dd").ToString();



        if (!IsPostBack)
        {         
        if (DropDownList1.Text != "")
        {
            fillGrid();
        }
            getTableName();

        }



        if (!IsPostBack)
        {
            int Id = 1;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select Max(Id) as MaxId from Bill", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                Id = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }

            TextBox1.Text = Id.ToString();
        }

       
    }



    protected void Button1_Click(object sender, EventArgs e)
    {

        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into Bill values(@i1,@i2,@i3,@i4,@i5,@i6,@i7)", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox3.Text);
            cmd.Parameters.AddWithValue("@i4", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i5", TextBox5.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox6.Text);
            cmd.Parameters.AddWithValue("@i7", TextBox7.Text);
           
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully data added')</script>");
                
                fillGrid();

                //ClearAll();

            }
            else
            {
                Response.Write("<script>alert('Unsucessfully data added')</script>");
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
            SqlCommand cmd = new SqlCommand("update Bill set Date=@i2,TableNo=@i3,TableName=@i4,TablePlace=@i5,Username=@i6,Usermobileno=@i7 where Id=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox3.Text);
            cmd.Parameters.AddWithValue("@i4", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i5", TextBox5.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox6.Text);
            cmd.Parameters.AddWithValue("@i7", TextBox7.Text);
           
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully updated')</script>");
                fillGrid();
                
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully updated')</script>");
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
        SqlCommand cmd = new SqlCommand("delete from Bill where Id=@i1", con);
        cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
        con.Open();
        success = cmd.ExecuteNonQuery();
        con.Close();

        if (success > 0)
        {
            Response.Write("<script>alert('Sucessfully deleted row')</script>");
            fillGrid();
           
            ClearAll();
        }
        else
        {
            Response.Write("<script>alert('Unsucessfully deleted row')</script>");
        }

    }



    protected void Button4_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int count = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            for (int i = 0; i < GridView3.Rows.Count; i++)
            {
                SqlCommand cmd = new SqlCommand("insert into Bill1 values(@i0,@i1,@i2,@i3,@i4,@i5,@i6)", con);
                cmd.Parameters.AddWithValue("@i0", TextBox1.Text);
                cmd.Parameters.AddWithValue("@i1", GridView3.Rows[i].Cells[0].Text);
                cmd.Parameters.AddWithValue("@i2", GridView3.Rows[i].Cells[1].Text);
                cmd.Parameters.AddWithValue("@i3", GridView3.Rows[i].Cells[2].Text);
                cmd.Parameters.AddWithValue("@i4", GridView3.Rows[i].Cells[3].Text);
                cmd.Parameters.AddWithValue("@i5", GridView3.Rows[i].Cells[4].Text);
                cmd.Parameters.AddWithValue("@i6", TextBox9.Text);
                con.Open();
                int s = cmd.ExecuteNonQuery();
                con.Close();

                if (s > 0)
                {
                    count++;
                }
            }

            if (count == GridView3.Rows.Count)
            {

                Response.Write("<script>alert('Sucessfully data added')</script>");


                int success = 0;
                SqlCommand cmd = new SqlCommand("delete from orders where TableName=@i1", con);
                cmd.Parameters.AddWithValue("@i1", DropDownList1.Text);
                con.Open();
                success = cmd.ExecuteNonQuery();
                con.Close();

                if (success > 0)
                {
                    Response.Write("<script>alert('Sucessfully deleted row')</script>");

                }
                else
                {
                    Response.Write("<script>alert('Unsucessfully deleted row')</script>");
                }


                fillGrid1();
                ClearAll();
            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message.ToString());
        }
    }
  

    public void fillGrid()
    {
        try
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("Select * from Bill where Id=@i1", con);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@i1", TextBox1.Text);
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


    public void fillGrid1()
    {
        try
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select t1.Username,t1.Usermobileno,t1.Id,t1.Date ,t2.* from Bill t1 left join Bill1 t2 on t1.Id=t2.Id where t1.Id=@i1", con);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@i1", TextBox1.Text);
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


    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {

        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("Select No,Place from Tables where Name=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList1.Text);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            TextBox3.Text = dt.Rows[0]["No"].ToString();
            TextBox5.Text = dt.Rows[0]["Place"].ToString();

        }


        SqlDataAdapter da1 = new SqlDataAdapter("Select TableNo,ItemName,ItemPrice,Quantity,Total from orders where TableName=@i1", con);
        da1.SelectCommand.Parameters.AddWithValue("@i1", DropDownList1.Text);

        DataTable dt1 = new DataTable();
        da1.Fill(dt1);
        GridView3.DataSource = null;
        GridView3.DataSource = dt1;
        GridView3.DataBind();
        GridView3.Visible = true;
        int TotalAmount = 0;
        for (int i = 0; i < dt1.Rows.Count; i++)
        {
            TotalAmount = TotalAmount + Convert.ToInt32(dt1.Rows[i]["Total"].ToString());
        }
        TextBox9.Text = TotalAmount.ToString();

        fillGrid1();
                 

    }


    void getTableName()
    {
        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("select Name from Tables", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("Select Table Name");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DropDownList1.Items.Add(dt.Rows[i]["Name"].ToString());
            }
        }
    }



    protected void TextBox8_TextChanged(object sender, EventArgs e)
    {
        if (TextBox8.Text != "")
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
                SqlDataAdapter da = new SqlDataAdapter("Select * from Bill where TableName like '%" + TextBox8.Text + "%'", con);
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


   

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox1.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
        TextBox2.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[2].Text.ToString()).ToString("yyyy-MM-dd");
        TextBox3.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
        DropDownList1.Text = GridView1.SelectedRow.Cells[4].Text.ToString();
        TextBox5.Text = GridView1.SelectedRow.Cells[5].Text.ToString();
        TextBox6.Text = GridView1.SelectedRow.Cells[6].Text.ToString();
        TextBox7.Text = GridView1.SelectedRow.Cells[7].Text.ToString();
    }
  


    public void ClearAll()
    {
        TextBox1.Text = "";
        TextBox2.Text = "";
        DropDownList1.SelectedIndex = 0;
        TextBox3.Text = "";
        TextBox5.Text = "";
        TextBox6.Text = "";
        TextBox7.Text = "";
    }

    
}