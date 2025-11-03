<%@ Page Title="" Language="C#" EnableEventValidation="false" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="items.aspx.cs" Inherits="items" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="content-wrapper">
            <!-- Content -->

            <div class="container-xxl flex-grow-1 container-p-y">
              <h4 class="fw-bold py-3 mb-4">Item Layouts</h4>

              <!-- Basic Layout -->
              <div class="row-md-4">
                <div class="col-12">
                  <div class="card mb-4">
                   
                   
                    <div class="card-body">
                       <form>


                             <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-fullname">Item code</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-sitemap"></i></span>
                             <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ReadOnly="True" ></asp:TextBox>
                          </div>
                        </div>


                            <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Category</label>
                          <div class="input-group input-group-merge">                         
                            
                               <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server" AutoPostBack="True">
                                  <asp:ListItem>Select Category Name</asp:ListItem>
                                  <asp:ListItem>Snacks</asp:ListItem>
                                  <asp:ListItem>Ice-creams</asp:ListItem>
                                  <asp:ListItem>Roti</asp:ListItem>
                                  <asp:ListItem>Curry</asp:ListItem>
                                  <asp:ListItem>Rice</asp:ListItem>
                              </asp:DropDownList>
                              </div>
                                </div>                 
                        



                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-company">Item Name</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-company2" class="input-group-text"><i class="bx bx-sitemap"></i
                            ></span>
                           <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Item Name" ControlToValidate="TextBox2" ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>
                              

                               

                             <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">stock</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-store-alt"></i></span>
                            <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Stock" ControlToValidate="TextBox4" ForeColor="Red"></asp:RequiredFieldValidator>
                           </div>
                          
                        


                              <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">price</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-rupee"></i></span>                            
                            <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Price" ControlToValidate="TextBox5" ForeColor="Red"></asp:RequiredFieldValidator>
                           </div>
                          
                        
                         
                       <center>
                           <asp:Button ID="Button1" cssclass="btn btn-primary" runat="server" Text="Submit" OnClick="Button1_Click"></asp:Button>
 
                            <asp:Button ID="Button2" cssclass="btn btn-primary" runat="server" Text="Update" OnClick="Button2_Click"></asp:Button>

                            <asp:Button ID="Button3" cssclass="btn btn-primary" runat="server" Text="Delete" OnClick="Button3_Click"></asp:Button>
                   
                         
                        </center>   
                           <br />
                           <br />


                           <div class="mb-3">
                           <label class="form-label" for="basic-icon-default-email">Search</label>
                          <div class="input-group input-group-merge">                           
                           <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>                            
                            <asp:TextBox ID="TextBox6" placeholder="Search Item Name..." CssClass="form-control" runat="server" AutoPostBack="True" OnTextChanged="TextBox6_TextChanged" TextMode="Search"></asp:TextBox>
                          </div>
                          </div>  
                          

             
        <div class="table-responsive text-nowrap">             


                           <asp:GridView ID="GridView1" class="table" runat="server" AutoGenerateColumns="False" DataKeyNames="Code" DataSourceID="SqlDataSource2" EmptyDataText="There are no data records to display." BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" GridLines="None" ForeColor="Black" OnSelectedIndexChanged="GridView1_SelectedIndexChanged1">
                               <AlternatingRowStyle BackColor="PaleGoldenrod" />
                               <Columns>
                                   <asp:CommandField ShowSelectButton="True" />
                                   <asp:BoundField DataField="Code" HeaderText="Code" ReadOnly="True" SortExpression="Code" />
                                   <asp:BoundField DataField="Category" HeaderText="Category" SortExpression="Category" />
                                   <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                                   <asp:BoundField DataField="Stock" HeaderText="Stock" SortExpression="Stock" />
                                   <asp:BoundField DataField="Price" HeaderText="Price" SortExpression="Price" />
                               </Columns>
                               <FooterStyle BackColor="Tan" />
    <HeaderStyle BackColor="Tan" Font-Bold="True"/>
                               <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                               <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                               <SortedAscendingCellStyle BackColor="#FAFAE7" />
                               <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                               <SortedDescendingCellStyle BackColor="#E1DB9C" />
                               <SortedDescendingHeaderStyle BackColor="#C2A47B" />
                           </asp:GridView>
                           <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:tblUsersConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Items] ORDER BY [Code] DESC">
                           </asp:SqlDataSource>


</div>





                       </form>
                    </div>
                  </div>
                </div>
              </div>
            </div>
        </div>
         
</asp:Content>

