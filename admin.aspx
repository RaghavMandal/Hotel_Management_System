<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="admin.aspx.cs" Inherits="admin" %>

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
													<div class="stat-panel-title text-uppercase">Reg. Staff</div>
												</div>
											</div>
											<a href="RptUsersList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-success text-light">
												<div class="stat-panel text-center">
												

													<div class="stat-panel-number h1 "><asp:Label ID="Label2" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Items List</div>
												</div>
											</div>
											<a href="StockReport.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-info text-light">
												<div class="stat-panel text-center">

													<div class="stat-panel-number h1 "><asp:Label ID="Label3" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Tables List</div>
												</div>
											</div>
											<a href="RetTablesList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
									<div class="col-md-3">
										<div class="panel panel-default">
											<div class="panel-body bk-warning text-light">
												<div class="stat-panel text-center">
											<div class="stat-panel-number h1 "><asp:Label ID="Label4" runat="server" Text=""></asp:Label></div>
													<div class="stat-panel-title text-uppercase">Billing Details</div>
												</div>
											</div>
											<a href="RptBillingList.aspx" class="block-anchor panel-footer text-center">Full Detail</a>
										</div>
									</div>
								</div>
							</div>
						</div>
  </div>

</asp:Content>

