using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class inword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        TextBox2.Text = DateTime.Now.ToString("yyyy-MM-dd").ToString();

        if (!IsPostBack)
        {
            if (DropDownList1.Text != "")
            {
               
            }

            getCategory();

        }


        if (!IsPostBack)
        {
            int InwardNo = 1;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select Max(InwardNo) as MaxId from Inward", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                InwardNo = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }
           

            TextBox1.Text = InwardNo.ToString();
        }



        if (Session["Name"] != null)
        {
            TextBox8.Text = Session["Name"].ToString();
        }
     
    }



    protected void Button1_Click(object sender, EventArgs e)
    {

        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("insert into Inward values(@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8)", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i4", TextBox4.Text);
            cmd.Parameters.AddWithValue("@i5", DropDownList3.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox6.Text);
            cmd.Parameters.AddWithValue("@i7", TextBox7.Text);
            cmd.Parameters.AddWithValue("@i8", TextBox8.Text);
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully data added')</script>");
                GridView1.DataBind();
                PageLoad();
                ClearAll();            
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


    protected void Button2_Click1(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection();
        try
        {
            int success = 0;
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlCommand cmd = new SqlCommand("update Inward set InwardDate=@i2,ItemName=@i3,ItemCode=@i4,Category=@i5,Quantity=@i6,Price=@i7,Supplier=@i8 where InwardNo=@i1", con);
            cmd.Parameters.AddWithValue("@i1", TextBox1.Text);
            cmd.Parameters.AddWithValue("@i2", TextBox2.Text);
            cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@i4", TextBox4.Text);
            cmd.Parameters.AddWithValue("@i5", DropDownList3.Text);
            cmd.Parameters.AddWithValue("@i6", TextBox6.Text);
            cmd.Parameters.AddWithValue("@i7", TextBox7.Text);
            cmd.Parameters.AddWithValue("@i8", TextBox8.Text);
            con.Open();
            success = cmd.ExecuteNonQuery();

            if (success > 0)
            {
                Response.Write("<script>alert('Sucessfully updated data')</script>");
                GridView1.DataBind();
                PageLoad();
                ClearAll();
            }
            else
            {
                Response.Write("<script>alert('Unsucessfully updated data')</script>");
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
        SqlCommand cmd = new SqlCommand("delete from Inward where InwardNo=@i1", con);
        cmd.Parameters.AddWithValue("@i1", TextBox1.Text);

        con.Open();
        success = cmd.ExecuteNonQuery();
        con.Close();

        if (success > 0)
        {
            Response.Write("<script>alert('Sucessfully deleted row')</script>");
            GridView1.DataBind();
            PageLoad();
            ClearAll();          
        }
        else
        {
            Response.Write("<script>alert('Unsucessfully deleted row')</script>");
        }

    }



    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox1.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
        TextBox2.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[2].Text.ToString()).ToString("yyyy-MM-dd");
        DropDownList3.Text = GridView1.SelectedRow.Cells[5].Text.ToString();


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



        TextBox4.Text = GridView1.SelectedRow.Cells[4].Text.ToString();
        DropDownList1.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
        TextBox6.Text = GridView1.SelectedRow.Cells[6].Text.ToString();
        TextBox7.Text = GridView1.SelectedRow.Cells[7].Text.ToString();
        TextBox8.Text = GridView1.SelectedRow.Cells[8].Text.ToString();
    }

    


        protected void TextBox9_TextChanged(object sender, EventArgs e)
        {
            if (TextBox9.Text!="")
            {
                try
                {
                    SqlConnection con = new SqlConnection();
                    con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
                    SqlDataAdapter da = new SqlDataAdapter("Select * from Inward where ItemName like '%" + TextBox9.Text + "%'", con);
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


  
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("Select Code,Stock,Price from Items where Name=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList1.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                TextBox4.Text = dt.Rows[0]["Code"].ToString();
                TextBox6.Text = dt.Rows[0]["Stock"].ToString();
                TextBox7.Text = dt.Rows[0]["Price"].ToString();
            }
            else
            {
                Response.Write("<script>alert('Item not found')</script>");
            }
        }
    



        public void ClearAll()
        {
            TextBox4.Text="";
            TextBox6.Text="";
            TextBox7.Text="";
            DropDownList1.SelectedIndex = 0;
            DropDownList3.SelectedIndex = 0;            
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


        protected void DropDownList3_TextChanged(object sender, EventArgs e)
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



    public void PageLoad()
        {
            int InwardNo = 1;
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
            SqlDataAdapter da = new SqlDataAdapter("select Max(InwardNo) as MaxId from Inward", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                InwardNo = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }


            TextBox1.Text = InwardNo.ToString();
        }

}

    
