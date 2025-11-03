<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeFile="signup.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head>
    <meta charset="utf-8" />
    <meta
      name="viewport"
      content="width=device-width, initial-scale=1.0, user-scalable=no, minimum-scale=1.0, maximum-scale=1.0"
    />


    <meta name="description" content="" />

    <!-- Favicon -->
    <link rel="icon" type="image/x-icon" href="../assets/img/favicon/hotel logo.png" />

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
    <!-- Content -->

    <div class="container-xxl">
      <div class="authentication-wrapper authentication-basic container-p-y">
        <div class="authentication-inner">
          <!-- Register Card -->
          <div class="card">
            <div class="card-body">
              <!-- Logo -->
              <div class="app-brand justify-content-center">
                <a href="index.html" class="app-brand-link gap-2">
                
                    <img src="assets/img/favicon/hotel logo.png" />
                    
                    <span class="app-brand-text demo text-body fw-bolder">SignUp</span>
                </a>
              </div>
              <!-- /Logo -->

              </div>

            

                <div class="mb-3">
                    <label for="username" class="form-label">Name</label>      <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1" ForeColor="#CC0000">*</asp:RequiredFieldValidator> 
                    <div class="input-group input-group-merge">               
                        <asp:TextBox ID="TextBox1" CssClass="form-control" placeholder="Enter your Name" runat="server"></asp:TextBox>
                        </div>                      
                        </div>



                <div class="mb-3">
                  <label for="email" class="form-label">Email</label>       <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox2" ErrorMessage="*" ForeColor="#CC0000"></asp:RequiredFieldValidator>   
                       <div class="input-group input-group-merge">                 
                        <asp:TextBox ID="TextBox2" CssClass="form-control" placeholder="Enter your Email" runat="server"></asp:TextBox>  
                     </div>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Enter Valid Email" ControlToValidate="TextBox2" Display="Dynamic" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </div>



                <div class="mb-3 form-password-toggle">
                  <label class="form-label" for="password">Password</label>
                  <div class="input-group input-group-merge">                 
            <asp:TextBox ID="TextBox3" CssClass="form-control" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;"
                      aria-describedby="password" runat ="server" TextMode="Password"></asp:TextBox>
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide">     </i></span>
                  </div>
                </div>


                  <div class="mb-3 form-password-toggle">
                  <label class="form-label" for="password"> Confirm Password</label>
                  <div class="input-group input-group-merge">                 
                   <asp:TextBox ID="TextBox4" CssClass="form-control" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;" aria-describedby="password"  runat="server" TextMode="Password"></asp:TextBox>
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i></span>
                      </div>
                      <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextBox3" Display="Dynamic" ErrorMessage="Please enter Password" ForeColor="#CC0000"></asp:RequiredFieldValidator><asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="TextBox3" ControlToValidate="TextBox4" ErrorMessage="Password and Confirm Password Should be Same" ForeColor="#CC0000" Display="Dynamic"></asp:CompareValidator>
                    </div>



                  <div class="mb-3">
                  <label class="form-label" for="number">Contact No.</label>
                  <div class="input-group input-group-merge">
                  <asp:TextBox ID="TextBox5" CssClass="form-control" placeholder="Enter Your Contact No." runat ="server"></asp:TextBox>
                  </div>
                  <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TextBox5" ErrorMessage="Enter Mobile No." ForeColor="Red"></asp:RequiredFieldValidator>
                   </div>

                <center>
                    
               <div class="mb-3">

               <a href="login.aspx">
              <asp:Button ID="Button1" CssClass="btn btn-primary d-block" runat="server" Text="Register" OnClick="Button1_Click" />
               </a>

                </div>

                </center>
              

              <p class="text-center">
                <span>Already have an account?</span>
                <a href="login.aspx">
                  <span>Login</span>
                </a>
              </p>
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
