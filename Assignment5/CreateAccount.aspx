<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateAccount.aspx.cs" Inherits="Assignment5.CreateAccount" %>
<!-- Matthew Blaire -->
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
</head>
<body>
    <form id="createAccount" runat="server">
        <h2>Create Account</h2>
        <p>Username</p>
        <p>
            <asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox>
        </p>
        <p>Email</p>
        <p>
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" ></asp:TextBox>
        </p>
        <p>Password</p>
        <p>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" ></asp:TextBox>
        </p>
        <p>Captcha</p>
            <asp:Image ID="imgCaptcha" runat="server" ImageUrl="~/imageVerifier.aspx" />
        <p></p>
            <asp:TextBox ID="txtCaptcha" runat="server"></asp:TextBox>
        <p>
            <asp:Label ID="lblError" runat="server" Text="" ForeColor="#FF0066"></asp:Label>
        </p>
        <p>
            <asp:HyperLink ID="LoginLink" runat="server" NavigateUrl="~/Login.aspx">Log In</asp:HyperLink>
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnCreate" runat="server" Text="Create Account" OnClick="btnCreate_Click" />
        </p>

        <div>
        </div>
    </form>
</body>
</html>
