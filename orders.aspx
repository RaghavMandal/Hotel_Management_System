<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="orders.aspx.cs" Inherits="orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



    <div class="content-wrapper">
            <!-- Content -->

            <div class="container-xxl flex-grow-1 container-p-y">
              <h4 class="fw-bold py-3 mb-4">Orders Layouts</h4>

              <!-- Basic Layout -->
              <div class="row-md-4">
                <div class="col-12">
                  <div class="card mb-4">
                   
                   
                    <div class="card-body">
                       <form>
                             <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-fullname">Table No</label>
                           <div class="input-group input-group-merge">
                            <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-table"></i></span>
                             <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                        </div>
                           
                           
                           
                             
                            <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-company">Table Name</label>
                          <div class="input-group input-group-merge">
                            <asp:DropDownList ID="DropDownList2" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged"></asp:DropDownList>
                          </div>
                        </div>
                     
                            
                        
                           <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Table Place</label>
                          <div class="input-group input-group-merge">
                           <span class="input-group-text"><i class="bx bx-table"></i></span>
                             <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                          </div>
                        
                               
                           
                                  <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Category</label>
                          <div class="input-group input-group-merge">                         
                            
                               <asp:DropDownList ID="DropDownList3" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged">
                              </asp:DropDownList>
                              </div>
                                </div>                 
                       
                            <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Item Name</label>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="DropDownList1">*</asp:RequiredFieldValidator>
                             <div class="input-group input-group-merge">
                             <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
                          </div>
                            </div>
                        

                           
                     



                              <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Price</label>
                          <div class="input-group input-group-merge">
                            <span class="input-group-text"><i class="bx bx-rupee"></i></span>
                          <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server" ReadOnly="True"></asp:TextBox>
                          </div>
                              </div>



                            <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Quantity</label>
                          <div class="input-group input-group-merge">
                           <span class="input-group-text"><i class="bx bx-list-ul"></i></span>
                           <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server" AutoPostBack="True" OnTextChanged="TextBox6_TextChanged" TextMode="Number"></asp:TextBox>
                          </div>
                             </div>
                          



                            <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Total</label>
                          <div class="input-group input-group-merge">
                            <span class="input-group-text"><i class="bx bx-rupee"></i></span>
                             <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server" ReadOnly="True"></asp:TextBox>
                           </div>
                           </div>
                          
                          
                        <br />
   <center>

                    <asp:Button ID="Button1" CssClass="btn btn-primary" runat="server" Text="ADD" OnClick="Button1_Click" />
                         
                    <asp:Button ID="Button2" CssClass="btn btn-primary" runat="server" Text="Update" OnClick="Button2_Click"></asp:Button>
       
                    <asp:Button ID="Button3" CssClass="btn btn-primary" runat="server" Text="Delete" OnClick="Button3_Click"></asp:Button>      

   </center> 
                      
                           <br />
                           <br /> 
                           
                           

                            <div class="mb-3">
                             <label class="form-label" for="basic-icon-default-email">Search</label>
                          <div class="input-group input-group-merge">
                          <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>
                            <asp:TextBox ID="TextBox8" placeholder="Search Table Name..." CssClass="form-control" runat="server" AutoPostBack="True" OnTextChanged="TextBox8_TextChanged" TextMode="Search"></asp:TextBox>
                            </div>
                             </div>  
                        
                   
                           
                                   
             <div class="table-responsive text-nowrap">               
                           
               <asp:GridView ID="GridView1" CssClass="table" runat="server" AutoGenerateColumns="False" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" DataSourceID="SqlDataSource1" ForeColor="Black" GridLines="None" EmptyDataText="There are no data records to display." OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                     <AlternatingRowStyle BackColor="PaleGoldenrod" />
                     <Columns>
                         <asp:CommandField ShowSelectButton="True" />
                         <asp:BoundField DataField="TableNo" HeaderText="TableNo" SortExpression="TableNo" />
                         <asp:BoundField DataField="TableName" HeaderText="TableName" SortExpression="TableName" />
                         <asp:BoundField DataField="TablePlace" HeaderText="TablePlace" SortExpression="TablePlace" />
                         <asp:BoundField DataField="Category" HeaderText="Category" SortExpression="Category" />
                         <asp:BoundField DataField="ItemName" HeaderText="ItemName" SortExpression="ItemName" />
                         <asp:BoundField DataField="ItemPrice" HeaderText="ItemPrice" SortExpression="ItemPrice" />
                         <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                         <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />
                     </Columns>
                     <FooterStyle BackColor="Tan" />
                     <HeaderStyle BackColor="Tan" Font-Bold="True" />
                     <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                     <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                     <SortedAscendingCellStyle BackColor="#FAFAE7" />
                     <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                     <SortedDescendingCellStyle BackColor="#E1DB9C" />
                     <SortedDescendingHeaderStyle BackColor="#C2A47B" />
                 </asp:GridView>
                 <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:tblUsersConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [orders]"></asp:SqlDataSource>
</div>
                           

                       </form>
    <br /><br /><br />
                    </div>
                  </div>
                </div>
              </div>
            </div>

        </div>
</asp:Content>

