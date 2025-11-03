using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

public partial class forgotpassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        string name = "";  
        string password = "";
        SqlConnection con = new SqlConnection();
        con.ConnectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30";
        SqlCommand cmd =new SqlCommand("select name, password from users where email=@i1", con);  
        cmd.Parameters.AddWithValue("@i1", TextBox1.Text);  
        con.Open();  
        using(SqlDataReader sdr = cmd.ExecuteReader()) {  
  
            if (sdr.Read()) {  
                name = sdr["name"].ToString();  
                password = sdr["password"].ToString();  
  
            }  
  
        }  
        con.Close();  
  
        if (!string.IsNullOrEmpty(password)) {  
            MailMessage msg = new MailMessage();  
            msg.From = new MailAddress("raghavmandal12345@gmail.com");  
            msg.To.Add(TextBox1.Text);  
            msg.Subject = " Recover your Password";  
            msg.Body = ("Your Username is:" + name + "<br/><br/>" + "Your Password is:" + password);  
            msg.IsBodyHtml = true;  
  
            SmtpClient smt = new SmtpClient();  
            smt.Host = "smtp.gmail.com";  
            System.Net.NetworkCredential ntwd = new NetworkCredential();  
            ntwd.UserName = "raghavmandal12345@gmail.com"; //Your Email ID  
            ntwd.Password = "eyol qtnm nihc wrvc"; // Your Password  
            smt.UseDefaultCredentials = true;  
            smt.Credentials = ntwd;  
            smt.Port = 587;  
            smt.EnableSsl = true;  
            smt.Send(msg);  
            Label1.Text = "Your Username and Password Sent Successfully";  
            Label1.ForeColor = System.Drawing.Color.ForestGreen;
            TextBox1.Text = "";
        }  
    }

    

    
}