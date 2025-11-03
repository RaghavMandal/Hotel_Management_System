<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="RptDailyIncomeList.aspx.cs" Inherits="RptDailyIncomeList" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="card-body">

           <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-company">Search Date</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-company2" class="input-group-text"><i class="bx bx-calendar"></i></span>
                           <asp:TextBox ID="TextBox1" CssClass="form-control" OnTextChanged="TextBox1_TextChanged" AutoPostBack="true" runat="server" TextMode="Date"></asp:TextBox>
                          </div>
                        </div>
                     

    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="970px" style="margin-right: 0px">
        <LocalReport ReportPath="Report7.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>

    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData" TypeName="DailyincomeTableAdapters.Bill1TableAdapter"></asp:ObjectDataSource>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        </div>
</asp:Content>

