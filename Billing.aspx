<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="Billing.aspx.cs" Inherits="Billing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



    <div class="content-wrapper">
            <!-- Content -->

            <div class="container-xxl flex-grow-1 container-p-y">
              <h4 class="fw-bold py-3 mb-4">Billing Layout</h4>

              <!-- Basic Layout -->
              <div class="row-md-4">
                <div class="col-12">
                  <div class="card mb-4">
                   
                   
                    <div class="card-body">
                       <form>
                          
                           
                           
                            <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-fullname">Bill no</label>
                          <div class="input-group input-group-merge">
                         <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-user"></i></span>
                         <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ReadOnly="True" ></asp:TextBox>
                          </div>
                           </div>


                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-company">Bill Date</label>
                          <div class="input-group input-group-merge">
                           <span id="basic-icon-default-company2" class="input-group-text"><i class="bx bx-calendar"></i></span>
                           <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" TextMode="Date"></asp:TextBox>
                          </div>
                        </div>

                              
                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">table No.</label>
                          <div class="input-group input-group-merge">                           
                          <span class="input-group-text"><i class="bx bx-table"></i></span>                            
                          <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                        </div>
                      

                        <div class="mb-3">
                        <label class="form-label" for="basic-icon-default-email">table Name</label>
                        <div class="input-group input-group-merge">              
                          <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
                          </div>
                          </div>
                          
                  

                         <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Table Place</label>
                          <div class="input-group input-group-merge">                         
                            <span class="input-group-text"><i class="bx bx-table"></i></span>                            
                            <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                           </div>
                          
                   

                              <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Customer Name</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-user"></i></span>                            
                            <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Username" ControlToValidate="TextBox6" ForeColor="Red"></asp:RequiredFieldValidator>
                              </div>
                        
                                                                                              
                               <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Customer Mobile No.</label>
                          <div class="input-group input-group-merge">         
                           <span class="input-group-text"><i class="bx bx-user"></i></span>
                           <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter Mobile No." ControlToValidate="TextBox7" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>


                      
                                            
                         
        <center>
                            
                            
                            <asp:Button ID="Button1" cssclass="btn btn-primary" runat="server" Text="Submit" OnClick="Button1_Click" />


                           <asp:Button ID="Button2" cssclass="btn btn-primary" runat="server" Text="Update" OnClick="Button2_Click"></asp:Button>


                            <asp:Button ID="Button3" cssclass="btn btn-primary" runat="server" Text="Delete" OnClick="Button3_Click"></asp:Button>
    
       </center>
                             
                           
                           
                               <div class="mb-3">
                                <label class="form-label" for="basic-icon-default-email">Search</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>                            
                            <asp:TextBox ID="TextBox8" placeholder="Search Table Name..." CssClass="form-control" runat="server" AutoPostBack="True" OnTextChanged="TextBox8_TextChanged"></asp:TextBox>
                          </div>
                              </div>  
                       

           <div class="table-responsive text-nowrap">
             <h3>Billing Details </h3>

            <asp:GridView ID="GridView1" CssClass="table" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource1" EmptyDataText="There are no data records to display." CellPadding="2" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" ForeColor="Black" GridLines="None" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px">
             <AlternatingRowStyle BackColor="PaleGoldenrod" />
             <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                <asp:BoundField DataField="Date" HeaderText="Date" SortExpression="Date" DataFormatString="{0:d}" />
                <asp:BoundField DataField="TableNo" HeaderText="TableNo" SortExpression="TableNo" />
                <asp:BoundField DataField="TableName" HeaderText="TableName" SortExpression="TableName" />
                <asp:BoundField DataField="TablePlace" HeaderText="TablePlace" SortExpression="TablePlace" />
                <asp:BoundField DataField="Username" HeaderText="Username" SortExpression="Username" />
                <asp:BoundField DataField="Usermobileno" HeaderText="Usermobileno" SortExpression="Usermobileno" />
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
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:tblUsersConnectionString1 %>" DeleteCommand="DELETE FROM [Bill] WHERE [Id] = @Id" InsertCommand="INSERT INTO [Bill] ([Id], [Date], [TableNo], [TableName], [TablePlace], [Username], [Usermobileno]) VALUES (@Id, @Date, @TableNo, @TableName, @TablePlace, @Username, @Usermobileno)" SelectCommand="SELECT [Id], [Date], [TableNo], [TableName], [TablePlace], [Username], [Usermobileno] FROM [Bill] ORDER BY [Id] DESC" UpdateCommand="UPDATE [Bill] SET [Date] = @Date, [TableNo] = @TableNo, [TableName] = @TableName, [TablePlace] = @TablePlace, [Username] = @Username, [Usermobileno] = @Usermobileno WHERE [Id] = @Id">
            <DeleteParameters>
                <asp:Parameter Name="Id" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Id" Type="Int32" />
                <asp:Parameter DbType="Date" Name="Date" />
                <asp:Parameter Name="TableNo" Type="Int32" />
                <asp:Parameter Name="TableName" Type="String" />
                <asp:Parameter Name="TablePlace" Type="String" />
                <asp:Parameter Name="Username" Type="String" />
                <asp:Parameter Name="Usermobileno" Type="Int64" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter DbType="Date" Name="Date" />
                <asp:Parameter Name="TableNo" Type="Int32" />
                <asp:Parameter Name="TableName" Type="String" />
                <asp:Parameter Name="TablePlace" Type="String" />
                <asp:Parameter Name="Username" Type="String" />
                <asp:Parameter Name="Usermobileno" Type="Int64" />
                <asp:Parameter Name="Id" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>

      </div>

 
<br />
<br />
                                                         
                             <div class="text-responsive text-nowrap">
                                 <h3>Ordered Items</h3>

                                  <asp:GridView ID="GridView3" CssClass="table" runat="server" EmptyDataText="There are no data items to display." CellPadding="4" ForeColor="#333333" GridLines="None">
                                      <AlternatingRowStyle BackColor="White" />
                                      <EditRowStyle BackColor="#2461BF" />
                                      <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                      <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                      <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                      <RowStyle BackColor="#EFF3FB" />
                                      <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                      <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                      <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                      <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                      <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                </asp:GridView>

                                  </div>
                           <br />



                                <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Grand Total</label>
                          <div class="input-group input-group-merge">                           
                            <span class="input-group-text"><i class="bx bx-rupee"></i></span>                            
                            <asp:TextBox ID="TextBox9" CssClass="form-control" runat="server" ReadOnly="True"></asp:TextBox>
                          </div>
                            </div>



                           <br />


                  <asp:Button ID="Button4" cssclass="btn btn-primary" runat="server" CausesValidation="false" Text="Save" OnClick="Button4_Click" />

                          

                              
                           <br />
                           <br />

                          
<div class="table-responsive text-nowrap">
    <h3>Total Billing of Customer</h3>

  <asp:GridView ID="GridView2" runat="server" cssClass="table" AutoGenerateColumns="False" EmptyDataText="There are no bill to display." BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" GridLines="None">
      <AlternatingRowStyle BackColor="PaleGoldenrod" />
      <Columns>
          <asp:BoundField DataField="Username" HeaderText="Customer Name">
          </asp:BoundField>
          <asp:BoundField DataField="Usermobileno" HeaderText="Customer Mobile No.">
          </asp:BoundField>
          <asp:BoundField DataField="Id" HeaderText="Bill No">        
          </asp:BoundField>
          <asp:BoundField DataField="Date" HeaderText="Bill Date" DataFormatString="{0:d}"> 
          </asp:BoundField>
          <asp:BoundField DataField="TableNo" HeaderText="Table No">
          </asp:BoundField>
          <asp:BoundField DataField="ItemName" HeaderText="Item Name">
          </asp:BoundField>
          <asp:BoundField DataField="ItemPrice" HeaderText="Item Price">
          </asp:BoundField>
          <asp:BoundField DataField="Quantity" HeaderText="Quantity">
          </asp:BoundField>
          <asp:BoundField DataField="Total" HeaderText="Total">
          </asp:BoundField>
            <asp:BoundField DataField="GrandTotal" HeaderText="Grand Total">
          </asp:BoundField>
      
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


</div>


                       </form>
                     
                    </div>
                  </div>
                 </div>
                </div>
              </div>
            </div>
         


</asp:Content>

