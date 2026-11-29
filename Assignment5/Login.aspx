<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Assignment5.Login" %>
<!-- Matthew Blaire -->
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <style>
        .LoginForm {
            width: 700px;
            background-color: #FFFFFF;
            margin: 0 auto;
            display: flex;
            flex-direction: column;
            align-items: center;
            padding-top: 20px;
            padding-left: 20px;
            padding-right: 20px;
            padding-bottom: 20px;
            margin-bottom: 20px;
            margin-top: 100px;
        }
.auto-style1, .auto-style2, .auto-style3, .auto-style4 {
    width: auto;
}   
        body {
            flex: 1;
            padding-left:20px;
            background-color: #EEEEEE;
        }
        .LoginForm h2 {
            width: 100%;
            text-align: center;
        }  
        .LoginForm p {
            text-align: center;
        }   
    </style>
</head>
<body>
    <form id="login" runat="server">
        <div class ="LoginForm">

            <h2>Login</h2>

                <table>
                    <tr>
                        <td class="auto-style2">Username: </td>
                        <td class="auto-style1"><asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="auto-style3">Password: </td>
                        <td class="auto-style4"><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" ></asp:TextBox></td>
                    </tr>
                </table>            
            <p>
                <asp:Label ID="lblError" runat="server" Text="" ForeColor="#FF0066"></asp:Label>
            </p>
            <p>
                <asp:Button ID="btnLogin" runat="server" Text="Log In" OnClick="btnLogin_Click" />
                &nbsp;&nbsp;&nbsp;
                <asp:HyperLink ID="CreateLink" runat="server" NavigateUrl="~/CreateAccount.aspx">Create Account</asp:HyperLink>
            </p>
        </div>
        

        <div>
        </div>
    </form>
</body>
</html>
