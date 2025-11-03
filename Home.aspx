<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <link rel="stylesheet" href="asset1/css/font-awesome.min.css"/>
	<!-- Sandstone Bootstrap CSS -->
	<link rel="stylesheet" href="asset1/css/bootstrap.min.css"/>
	<!-- Bootstrap Datatables -->
	<link rel="stylesheet" href="asset1/css/dataTables.bootstrap.min.css"/>
	<!-- Bootstrap social button library -->
	<link rel="stylesheet" href="asset1/css/bootstrap-social.css"/>
	<!-- Bootstrap select -->
	<link rel="stylesheet" href="asset1/css/bootstrap-select.css"/>
	<!-- Bootstrap file input -->
	<link rel="stylesheet" href="asset1/css/fileinput.min.css"/>
	<!-- Awesome Bootstrap checkbox -->
	<link rel="stylesheet" href="asset1/css/awesome-bootstrap-checkbox.css"/>
	<!-- Admin Stye -->
	<link rel="stylesheet" href="asset1/css/style.css"/>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="card-body">
        						<div class="row">
							<div class="col-md-12">
								<div class="row">
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-primary text-light">
												<div class="stat-panel text-center">

													<div class="stat-panel-number h1 "><asp:Label ID="Label1" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Items List</div>
												</div>
											</div>
											<a href="RptItemsList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-success text-light">
												<div class="stat-panel text-center">
												

													<div class="stat-panel-number h1 "><asp:Label ID="Label2" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Inward List</div>
												</div>
											</div>
											<a href="RptInwardList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-info text-light">
												<div class="stat-panel text-center">

													<div class="stat-panel-number h1 "><asp:Label ID="Label3" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Billing Details</div>
												</div>
											</div>
											<a href="RptBillingList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-warning text-light">
												<div class="stat-panel text-center">
											<div class="stat-panel-number h1 "><asp:Label ID="Label4" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Daily Income</div>
												</div>
											</div>
											<a href="RptDailyIncomeList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
								</div>
							</div>
						</div>
  </div>
    
    
    <asp:Label ID="Label5" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="Label6" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="Label7" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="Label8" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="Label9" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="Label10" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="Label11" runat="server" Text="Label"></asp:Label>
</asp:Content>

