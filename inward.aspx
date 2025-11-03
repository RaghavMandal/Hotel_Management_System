<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="inward.aspx.cs" Inherits="inword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


     <div class="content-wrapper">
            <!-- Content -->

            <div class="container-xxl flex-grow-1 container-p-y">
              <h4 class="fw-bold py-3 mb-4">Inword Layout</h4>

              <!-- Basic Layout -->
              <div class="row-md-4">
                <div class="col-12">
                  <div class="card mb-4">
                   
                   
                    <div class="card-body">
                       <form>

                             <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-fullname">Inword no</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-user"></i></span>                  
                            <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ReadOnly="True" ></asp:TextBox>
                          </div>
                            </div>


                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-company">Inword Date</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-company2" class="input-group-text"><i class="bx bx-calendar"></i></span>
                           <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" TextMode="Date"></asp:TextBox>
                          </div>
                        </div>
                        
                           
                           
                                <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Category</label>
                          <div class="input-group input-group-merge">                                                  
                               <asp:DropDownList ID="DropDownList3" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" OnTextChanged="DropDownList3_TextChanged">                                 
                              </asp:DropDownList>
                              </div>
                                </div>
                     
                     

                           
                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Item Name</label>
                          <div class="input-group input-group-merge">                        
                           <asp:DropDownList ID="DropDownList1" CssClass="form-control" Placeholder="Select Item Name" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
                          </div>
                            </div>


                             <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Item Code</label>
                          <div class="input-group input-group-merge">                        
                            <span class="input-group-text"><i class="bx bx-envelope"></i></span>                           
                            <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" ReadOnly="True"></asp:TextBox>
                          </div>
                            </div>
                          
                                                                                   


                               <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Stock</label>
                          <div class="input-group input-group-merge">                          
                            <span class="input-group-text"><i class="bx bx-list-ul"></i></span>                            
                            <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server" TextMode="Number"></asp:TextBox>
                          </div>
                               </div>
                                 

                               <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">price</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-rupee"></i></span>                            
                            <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                              </div>
                          
                       

                               <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">supplier</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-user"></i></span>                            
                            <asp:TextBox ID="TextBox8" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                          <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Supplier" ControlToValidate="TextBox8" ForeColor="Red"></asp:RequiredFieldValidator>
                         </div>
                          
                        
                         
                       <center>

                           <asp:Button ID="Button1" cssclass="btn btn-primary" runat="server" Text="Submit" OnClick="Button1_Click"></asp:Button>
 
                            <asp:Button ID="Button2" cssclass="btn btn-primary" runat="server" Text="Update" OnClick="Button2_Click1"></asp:Button>

                            <asp:Button ID="Button3" cssclass="btn btn-primary" runat="server" Text="Delete" OnClick="Button3_Click"></asp:Button>
                   
                       </center>   

                           <br />
                           <br />

                           <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Search</label>
                          <div class="input-group input-group-merge">                     
                            <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>                            
                            <asp:TextBox ID="TextBox9" placeholder="Search Item Name..." CssClass="form-control" runat="server" AutoPostBack="True" OnTextChanged="TextBox9_TextChanged" TextMode="Search"></asp:TextBox>
                          </div>
                           </div>  
                           
                                
                   <div class="table-responsive text-nowrap">
                                                                  
                        <asp:GridView ID="GridView1" CssClass="table table-hover" runat="server" AutoGenerateColumns="False" DataKeyNames="InwardNo" DataSourceID="SqlDataSource1" EmptyDataText="There are no data records to display." OnSelectedIndexChanged="GridView1_SelectedIndexChanged" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" GridLines="None">
                            <AlternatingRowStyle BackColor="PaleGoldenrod" />
                            <Columns>
                                <asp:CommandField ShowSelectButton="True" />
                                <asp:BoundField DataField="InwardNo" HeaderText="InwardNo" ReadOnly="True" SortExpression="InwardNo" />
                                <asp:BoundField DataField="InwardDate" HeaderText="InwardDate" SortExpression="InwardDate" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="ItemName" HeaderText="ItemName" SortExpression="ItemName" />
                                <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" SortExpression="ItemCode" />
                                <asp:BoundField DataField="Category" HeaderText="Category" SortExpression="Category" />
                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                                <asp:BoundField DataField="Price" HeaderText="Price" SortExpression="Price" />
                                <asp:BoundField DataField="Supplier" HeaderText="Supplier" SortExpression="Supplier" />
                            </Columns>
                            <FooterStyle BackColor="Tan" />
                            <HeaderStyle BackColor="Tan" Font-Bold="True" />
                            <PagerStyle ForeColor="DarkSlateBlue" HorizontalAlign="Center" BackColor="PaleGoldenrod" />
                            <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                            <SortedAscendingCellStyle BackColor="#FAFAE7" />
                            <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                            <SortedDescendingCellStyle BackColor="#E1DB9C" />
                            <SortedDescendingHeaderStyle BackColor="#C2A47B" />
                        </asp:GridView>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:tblUsersConnectionString1 %>" SelectCommand="SELECT DISTINCT * FROM [Inward] ORDER BY [InwardNo] DESC">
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

