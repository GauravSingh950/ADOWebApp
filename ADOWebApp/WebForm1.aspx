<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="ADOWebApp.WebForm1" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Management</title>
    <style type="text/css">
        #form1 {
            width: 800px;
            height: 500px;
            margin: 20px;
        }
        .field-label {
            display: inline-block;
            width: 100px;
            text-align: left;
            margin-right: 10px;
        }
        .field-row {
            margin-bottom: 15px;
        }
        .button-row {
            margin-top: 30px;
        }
        .btn {
            margin-right: 10px;
            width: 80px;
            height: 30px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>User Management Form</h2>
            
            <div class="field-row">
                <span class="field-label">First Name:</span>
                <asp:TextBox ID="txtFirstName" runat="server" Width="200px" Height="25px"></asp:TextBox>
            </div>
            
            <div class="field-row">
                <span class="field-label">Last Name:</span>
                <asp:TextBox ID="txtLastName" runat="server" Width="200px" Height="25px"></asp:TextBox>
            </div>
            
            <div class="field-row">
                <span class="field-label">Gender:</span>
                <asp:DropDownList ID="ddlGender" runat="server" Width="200px" Height="25px" AutoPostBack="true">
                    <asp:ListItem Text="Select Gender" Value="" />
                    <asp:ListItem Text="Male" Value="Male" />
                    <asp:ListItem Text="Female" Value="Female" />
                    <asp:ListItem Text="Others" Value="Others" />
                </asp:DropDownList>
            </div>
            
            <div class="field-row">
                <span class="field-label">City:</span>
                <asp:DropDownList ID="ddlCity" runat="server" Width="200px" Height="25px">
                    <asp:ListItem Text="Select City" Value="" />
                </asp:DropDownList>
            </div>
            
            <div class="field-row">
                <span class="field-label">IsActive:</span>
                <asp:DropDownList ID="ddlStatus" runat="server" Width="200px" Height="25px">
                    <asp:ListItem Text="Status" Value="" />
                </asp:DropDownList>
            </div>
            
            <div class="field-row">
                <asp:GridView ID="dataGridView1" runat="server" AutoGenerateColumns="true"></asp:GridView>
            </div>
            <div class="field-row">
                <asp:GridView ID="dataGridView1" runat="server" AutoGenerateColumns="true"></asp:GridView>
            </div>
            
            <div class="button-row">
                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn" OnClick="btnAddClick" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn" OnClientClick="alert('Update button clicked!'); return false;" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn" OnClientClick="alert('Delete button clicked!'); return false;" />
                <asp:Button ID="btnSelect" runat="server" Text="Select" CssClass="btn" OnClick="onSelectButton" />
            </div>
            
            <div style="margin-top: 20px;">
                <asp:Label ID="lblMessage" runat="server" ForeColor="Blue" Font-Bold="true"></asp:Label>
            </div>
            
            <div style="margin-top: 20px;">
                <asp:Label ID="lblCount" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>