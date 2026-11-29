<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Assignment5.Login" %>
<!-- Matthew Blaire -->
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
</head>
<body>
    <form id="login" runat="server">
        <h2>Login</h2>
        <p>Username</p>
        <p>
            <asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox>
        </p>
        <p>Password</p>
        <p>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" ></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="lblError" runat="server" Text="" ForeColor="#FF0066"></asp:Label>
        </p>
        <p>
            <asp:Button ID="btnLogin" runat="server" Text="Log In" OnClick="btnLogin_Click" />
            &nbsp;&nbsp;&nbsp;
            <asp:HyperLink ID="CreateLink" runat="server" NavigateUrl="~/CreateAccount.aspx">Create Account</asp:HyperLink>
        </p>

        <div>
        </div>
    </form>
</body>
</html>
