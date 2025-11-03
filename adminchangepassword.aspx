<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeFile="adminchangepassword.aspx.cs" Inherits="changepassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    

<meta charset="utf-8" />
    <meta
      name="viewport"
      content="width=device-width, initial-scale=1.0, user-scalable=no, minimum-scale=1.0, maximum-scale=1.0"
    />

    <title>Register Basic - Pages | Sneat - Bootstrap 5 HTML Admin Template - Pro</title>

    <meta name="description" content="" />

    <!-- Favicon -->
    <link rel="icon" type="image/x-icon" href="../assets/img/favicon/favicon.ico" />

    <!-- Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link
      href="https://fonts.googleapis.com/css2?family=Public+Sans:ital,wght@0,300;0,400;0,500;0,600;0,700;1,300;1,400;1,500;1,600;1,700&display=swap"
      rel="stylesheet"
    />

    <!-- Icons. Uncomment required icon fonts -->
    <link rel="stylesheet" href="../assets/vendor/fonts/boxicons.css" />

    <!-- Core CSS -->
    <link rel="stylesheet" href="../assets/vendor/css/core.css" class="template-customizer-core-css" />
    <link rel="stylesheet" href="../assets/vendor/css/theme-default.css" class="template-customizer-theme-css" />
    <link rel="stylesheet" href="../assets/css/demo.css" />

    <!-- Vendors CSS -->
    <link rel="stylesheet" href="../assets/vendor/libs/perfect-scrollbar/perfect-scrollbar.css" />

    <!-- Page CSS -->
    <!-- Page -->
    <link rel="stylesheet" href="../assets/vendor/css/pages/page-auth.css" />
    <!-- Helpers -->
    <script src="../assets/vendor/js/helpers.js"></script>

    <!--! Template customizer & Theme config files MUST be included after core stylesheets and helpers.js in the <head> section -->
    <!--? Config:  Mandatory theme config file contain global vars & default theme options, Set your preferred theme option in this file.  -->
    <script src="../assets/js/config.js"></script>


</head>
<body>
    <form id="form1" runat="server">
    <div>
    

      <div class="container-xxl">
      <div class="authentication-wrapper authentication-basic container-p-y">
        <div class="authentication-inner">
          <!-- Register Card -->
          <div class="card">
            <div class="card-body">
              <!-- Logo -->
              <div class="app-brand justify-content-center">
                <a href="" class="app-brand-link gap-2">
                 <img src="assets/img/favicon/hotel logo.png" />
                     <span class="app-brand-text demo text-body fw-bolder">Change Password</span>
                </a>
              </div>
              <!-- /Logo -->
              

              </div>


                   <div class="mb-3">
                  <label for="username" class="form-label">USERName</label>
                  <asp:TextBox ID="txtName" cssclass="form-control" runat="server" ></asp:TextBox>
                    </div>



                   <div class="mb-3 form-password-toggle">
                 <label for="username" class="form-label">Current Password</label> 
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="TextBox1" ForeColor="Red"></asp:RequiredFieldValidator>
                 <asp:Label ID="Label1" runat="server" ForeColor="#33CC33" Text="."></asp:Label>
                 <div class="input-group input-group-merge">
                 <asp:TextBox ID="TextBox1" cssclass="form-control" placeholder="Enter current password" runat="server" TextMode="Password"></asp:TextBox>
                  <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i> </span>
                  </div>
                   </div>



                <div class="mb-3 form-password-toggle">
                  <label for="email" class="form-label">New Password</label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="TextBox2" ForeColor="Red"></asp:RequiredFieldValidator>
                     <div class="input-group input-group-merge">
                    <asp:TextBox ID="TextBox2" cssclass="form-control" placeholder="Enter New Password" runat="server" TextMode="Password"></asp:TextBox>
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i> </span>
                 </div>
                </div>



                <div class="mb-3 form-password-toggle">
                  <label class="form-label" for="password">Confirm Password</label>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="TextBox3" ForeColor="Red"></asp:RequiredFieldValidator>
                    <div class="input-group input-group-merge">                 
                     <asp:TextBox ID="TextBox3" cssclass="form-control" placeholder="Enter Confirm Password" runat="server" TextMode="Password"></asp:TextBox>
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i> </span>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="TextBox2" ControlToValidate="TextBox3" ErrorMessage="New Password and Confirm Password does not match" ForeColor="Red"></asp:CompareValidator>
                 </div>
                </div>

                


              <div class="mb-3">
            <asp:Button ID="Button1" cssclass="btn btn-primary d-grid w-100" runat="server" Text="Submit" OnClick="Button1_Click" />
               </div>


              

              
            </div>
          </div>
          <!-- Register Card -->
        </div>
      </div>
    </div>

 

    <!-- Core JS -->
    <!-- build:js assets/vendor/js/core.js -->
    <script src="../assets/vendor/libs/jquery/jquery.js"></script>
    <script src="../assets/vendor/libs/popper/popper.js"></script>
    <script src="../assets/vendor/js/bootstrap.js"></script>
    <script src="../assets/vendor/libs/perfect-scrollbar/perfect-scrollbar.js"></script>

    <script src="../assets/vendor/js/menu.js"></script>
    <!-- endbuild -->

    <!-- Vendors JS -->

    <!-- Main JS -->
    <script src="../assets/js/main.js"></script>

    <!-- Page JS -->

    <!-- Place this tag in your head or just before your close body tag. -->
    <script async defer src="https://buttons.github.io/buttons.js"></script>


    
    </form>
</body>
</html>
