using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class orders : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        
        if (!IsPostBack)
        {
           getTableName();
           getCategory();
        }

        
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into orders values(@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8)", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", DropDownList2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox3.Text);
            cmd.Parameters.AddWithValue("@i4", DropDownList3.Text);
            cmd.Parameters.AddWithValue("@i5", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox5.Text);
            cmd.Parameters.AddWithValue("@i7", TextBox6.Text);
            cmd.Parameters.AddWithValue("@i8", TextBox7.Text);
          
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully order added')</script>");
                fillGrid();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully order added')</script>");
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
            SqlCommand cmd = new SqlCommand("update orders set TableName=@i2,TablePlace=@i3,Category=@i4,ItemName=@i5,ItemPrice=@i6,Quantity=@i7,Total=@i8 where TableNo=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", DropDownList2.Text);
            cmd.Parameters.AddWithValue("@i3", TextBox3.Text);
            cmd.Parameters.AddWithValue("@i4", DropDownList3.Text);
            cmd.Parameters.AddWithValue("@i5", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox5.Text);
            cmd.Parameters.AddWithValue("@i7", TextBox6.Text);
            cmd.Parameters.AddWithValue("@i8", TextBox7.Text);

            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully order updated')</script>");
                fillGrid();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully order updated')</script>");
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
        SqlCommand cmd = new SqlCommand("delete from orders where TableNo=@i1 and ItemName=@i2", con);
        cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
        cmd.Parameters.AddWithValue("@i2", DropDownList1.Text);

        con.Open();
        success = cmd.ExecuteNonQuery();
        con.Close();

        if (success > 0)
        {
            Response.Write("<script>alert('Sucessfully order deleted')</script>");
            fillGrid();
            ClearAll();
        }
        else
        {
            Response.Write("<script>alert('Unsucessfully order deleted')</script>");
        }
    }

   
    
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("Select Price from Items where Name=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList1.Text);

        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            TextBox5.Text = dt.Rows[0]["Price"].ToString();
        }
      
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
            DropDownList2.Items.Clear();
            DropDownList2.Items.Add("Select Table Name");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DropDownList2.Items.Add(dt.Rows[i]["Name"].ToString());
            }
        }
    }



    void getCategory()
    {

        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("select distinct Category from Items", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            DropDownList3.Items.Clear();
            DropDownList3.Items.Add("Select Category");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DropDownList3.Items.Add(dt.Rows[i]["Category"].ToString());
            }
        }
    }



    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {

        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("Select No,Place from Tables where Name=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList2.Text);

        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            TextBox1.Text = dt.Rows[0]["No"].ToString();
            TextBox3.Text = dt.Rows[0]["Place"].ToString();
            fillGrid();
        }
        //else
        //{
        //    Response.Write("<script>alert('Not found')</script>");
        //}

    }


    protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("Select * from Items where Category=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList3.Text);

        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("Select Item Name");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DropDownList1.Items.Add(dt.Rows[i]["Name"].ToString());
            }

        }
    }


    public void fillGrid()
    {
        try
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("Select * from orders where TableName=@i1", con);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList2.Text);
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



    protected void TextBox6_TextChanged(object sender, EventArgs e)
    {
        if (TextBox6.Text != "" && TextBox5.Text != "")
        {
            TextBox7.Text = (Convert.ToInt32(TextBox6.Text) * Convert.ToInt32(TextBox5.Text)).ToString();
        }
    }




    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox1.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
        DropDownList2.Text = GridView1.SelectedRow.Cells[2].Text.ToString();
        TextBox3.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
        DropDownList3.Text = GridView1.SelectedRow.Cells[4].Text.ToString();


        SqlConnection con = new SqlConnection();
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("Select * from Items where Category=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList3.Text);

        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("Select Item Name");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DropDownList1.Items.Add(dt.Rows[i]["Name"].ToString());
            }

        }


        DropDownList1.Text = GridView1.SelectedRow.Cells[5].Text.ToString();
        TextBox5.Text = GridView1.SelectedRow.Cells[6].Text.ToString();
        TextBox6.Text = GridView1.SelectedRow.Cells[7].Text.ToString();
        TextBox7.Text = GridView1.SelectedRow.Cells[8].Text.ToString();

    }



    protected void TextBox8_TextChanged(object sender, EventArgs e)
    {

        if (TextBox8.Text != "")
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
                SqlDataAdapter da = new SqlDataAdapter("Select * from orders where TableName like '%" + TextBox8.Text + "%' OR TablePlace like '%" + TextBox8.Text + "%' OR ItemName like '%" + TextBox8.Text + "%'", con);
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


    public void ClearAll()
    {
      //  TextBox1.Text = "";
      //  DropDownList2.SelectedIndex = 0;
      //  TextBox3.Text = "";
        DropDownList3.SelectedIndex = 0;
        DropDownList1.SelectedIndex = 0;
        TextBox5.Text = "";
        TextBox6.Text = "";
        TextBox7.Text = "";


    }


}