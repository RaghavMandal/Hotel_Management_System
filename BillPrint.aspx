<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="BillPrint.aspx.cs" Inherits="BillPrint" %>

<%@ Register assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script src="crystalreportviewers13/js/crviewer/crv.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="card-body">

        <div class="mb-3">
          <label class="form-label" for="basic-icon-default-email">Search</label>
            <div class="input-group input-group-merge">                           
             <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>                            
               <asp:TextBox ID="TextBox1" placeholder="Search Bill Id" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            
         </div>  
             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;          
        <asp:Button ID="Button1" cssclass="btn btn-primary" runat="server" Text="Show" OnClick="Button1_Click" />

        <asp:Button ID="Button2" cssclass="btn btn-primary" runat="server" Text="Print" OnClick="Button2_Click" />

        <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" />
    </div>


</asp:Content>

