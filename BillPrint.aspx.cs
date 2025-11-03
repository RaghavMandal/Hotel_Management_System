using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BillPrint : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("select * from Bill1 where Id=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1",TextBox1.Text);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ReportDocument rd = new ReportDocument();
            rd.Load(@"D:\Raghav\BillReport.rpt");
            rd.SetDataSource(dt);
            CrystalReportViewer1.ReportSource = rd;
            CrystalReportViewer1.RefreshReport();
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=E:\Hotel\App_Data\tblUsers.mdf;Integrated Security=True;Connect Timeout=30");
        SqlDataAdapter da = new SqlDataAdapter("select * from Bill1 where Id=@i1", con);
        da.SelectCommand.Parameters.AddWithValue("@i1",TextBox1.Text);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ReportDocument rd = new ReportDocument();
            rd.Load(@"D:\Raghav\BillReport.rpt");
            rd.SetDataSource(dt);
            CrystalReportViewer1.ReportSource = rd;
            CrystalReportViewer1.RefreshReport();
            rd.PrintToPrinter(1, false, 1, 1);
        }
    }
}