<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="tables.aspx.cs" Inherits="Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    

     <div class="content-wrapper">
            <!-- Content -->
         
            <div class="container-xxl flex-grow-1 container-p-y">
   
              <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light"></span>Table Layouts</h4>

              <!-- Basic Layout -->
              <div class="row-md-4">
                <div class="col-12">
                  <div class="card mb-4">
                 
                   
                    <div class="card-body">
                         <form>



                             <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-fullname">Table No.</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-table"></i></span>                       
                           <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ReadOnly="True"></asp:TextBox>
                           </div>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Table No." ControlToValidate="TextBox1" ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>



                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-company">Table Name</label>
                          <div class="input-group input-group-merge">
                            <span id="basic-icon-default-company2" class="input-group-text"
                              ><i class="bx bx-table"></i></span>
                           <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Table Name" ControlToValidate="TextBox2" ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>


                              
                        <div class="mb-3">
                          <label class="form-label" for="basic-icon-default-email">Table Place</label>
                          <div class="input-group input-group-merge">            
                            <span class="input-group-text"><i class="bx bx-table"></i></span>                           
                            <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                          </div>
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Table Place" ControlToValidate="TextBox3" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                          
                        
                         
     <center>


                           <asp:Button ID="Button1" cssclass="btn btn-primary" runat="server" Text="ADD" OnClick="Button1_Click"></asp:Button>


                           <asp:Button cssclass="btn btn-primary" CausesValidation="false" runat="server" Text="Update" OnClick="Button2_Click"></asp:Button>


                            <asp:Button ID="Button3" cssclass="btn btn-primary" CausesValidation="false" runat="server" Text="Delete" OnClick="Button3_Click"></asp:Button>

    </center>
<br />
  <br />



                            <div class="mb-3">
                             <label class="form-label" for="basic-icon-default-email">Search</label>
                               <div class="input-group input-group-merge">                          
                            <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>                           
                            <asp:TextBox ID="TextBox4" placeholder="Search Table Name..." CssClass="form-control" runat="server" AutoPostBack="True" OnTextChanged="TextBox4_TextChanged" TextMode="Search"></asp:TextBox>
                          </div>
                            </div>  
                          
                                          
         
         <div class="table-responsive text-nowrap">
           



<asp:GridView ID="GridView2" CssClass="table" runat="server" AutoGenerateColumns="False" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" DataKeyNames="No" EmptyDataText="There are no data records to display." DataSourceID="SqlDataSource2" OnSelectedIndexChanged="GridView2_SelectedIndexChanged" ForeColor="Black" GridLines="None">
                   
        <AlternatingRowStyle BackColor="PaleGoldenrod" />
        <Columns>
        <asp:CommandField ShowSelectButton="True" />
<asp:BoundField DataField="No" HeaderText="Table No" ReadOnly="True" SortExpression="No"></asp:BoundField>
<asp:BoundField DataField="Name" HeaderText="Table Name" SortExpression="Name"></asp:BoundField>
<asp:BoundField DataField="Place" HeaderText="Table Place" SortExpression="Place"></asp:BoundField>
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
 <asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:tblUsersConnectionString1 %>" SelectCommand="SELECT DISTINCT [No], [Name], [Place] FROM [Tables] ORDER BY [No] DESC" ID="SqlDataSource2">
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

