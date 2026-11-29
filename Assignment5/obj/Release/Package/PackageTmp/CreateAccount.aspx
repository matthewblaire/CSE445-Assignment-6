<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateAccount.aspx.cs" Inherits="Assignment5.CreateAccount" %>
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
            padding: 20px;
            margin-bottom: 20px;
            margin-top: 100px;
        }
        body {
            flex: 1;
            padding-left:20px;
            background-color: #EEEEEE;
        }
            .auto-style1 {
                width: 80px;
            }
            .auto-style2 {
                width: 539px;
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
    <form id="createAccount" runat="server">
        <div class="LoginForm">
            <h2>Create Account</h2>
            <table>
                <tr>
                    <td class="auto-style1">Username: </td>
                    <td class="auto-style2"><asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox></td>
                </tr>                
                <tr>
                    <td class="auto-style1">Email: </td>
                    <td class="auto-style2"><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" ></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style1">Password: </td>
                    <td class="auto-style2"><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" ></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="auto-style1">First Name: </td>
                    <td class="auto-style2">
                        <asp:TextBox ID="TextBox_FirstName" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Last Name: </td>
                    <td class="auto-style2">
                        <asp:TextBox ID="TextBox_LastName" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Bio: </td>
                    <td class="auto-style2"><asp:TextBox ID="TextBox_Bio" runat="server" Height="76px" Width="478px"></asp:TextBox></td>
                </tr>
            </table>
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
        </div>
    </form>
</body>
</html>
