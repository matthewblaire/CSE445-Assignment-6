<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="Assignment5.Member" %>
<%@ Register Src="~/LobbyDisplay.ascx" TagPrefix="uc" TagName="LobbyDisplay" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        nav ul {
            list-style: none;
            margin: 0;
            padding: 0;
            display: flex;
            background-color: #333;
        }
        nav ul li {
            padding: 12px 20px;
            display: inline-block;
        }
        nav ul li a {
            color: white;
            text-decoration: none;
        }
        nav ul li a:hover {
            background-color: #555;
        }
        .content_container {
            display: flex;
        }
        .content {
            flex: 1;
            padding-left:20px;
            background-color: #EEEEEE;
        }
        .sidebar {
            width: 100px;
            height: 500px;
            flex-shrink: 0;
            flex-direction: column;
        }
        .sidebar .Nav_Btn {
            display: block;
            width: 100%;
            text-align: left;
            background: none;
            border: none;
            padding: 10px 15px;
            font-size: 14px;
            color: #333;
            cursor: pointer;
        }
        .sidebar .Nav_Btn:hover,.sidebar .Nav_Btn.active {
            background: #007acc;
            color: white;
        }

        .profile {
            width: 700px;
            height: 200px;
            background-color: #FFFFFF;
            margin: 0 auto;
            display: flex;
            align-items: center;
            padding-top: 20px;
            padding-left: 20px;
            padding-right: 20px;
            padding-bottom: 20px;
            margin-bottom: 20px;
        }

        .avatar {
            width: 100px;
            height: 100px;
            border-radius: 50%;
            object-fit: cover;
            border-radius: 50%;
            margin-right: 20px;
        }
        .auto-style1 {
            width: 100px;
        }
        .EditProfile {
            padding-top: 20px;
            padding-left: 20px;
            padding-right: 20px;
            padding-bottom: 20px;
        }
        .auto-style2 {
            width: 104px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Page Links-->
        <nav>
            <ul>
                <li><a href="Default.aspx">Home</a></li>
                <li><a href="Member.aspx">Member Page</a></li>
                <li><a href="Staff.aspx" id="staffPageLink">Staff Page</a></li>
            </ul>
        </nav>

        <!-- Side bar & Multi-View Content Container -->
        <div class ="content_container">
            <!-- Sidebar-->
            <div class ="sidebar">
                <asp:Button ID="Button_Lobbies" runat="server" Text="Lobbies" CssClass="Nav_Btn" OnClick="Button_Lobbies_Click"/>
                <br />
                <asp:Button ID="Button_EditProfile" runat="server" Text="Edit Profile" CssClass="Nav_Btn" OnClick="Button_EditProfile_Click"/>
                <br />
                 <asp:Button ID="Button_Achievements" runat="server" Text="Achievements" CssClass="Nav_Btn" OnClick =" Button_Achievements_Click"/>
                <br />
                <asp:Button ID="Button_Settings" runat="server" Text="Settings" CssClass="Nav_Btn" OnClick="Button_Settings_Click"/>
                <br />
                <asp:Button ID="btnLogOut" runat="server" Text="Log Out" CssClass="Nav_Btn" OnClick="btnLogOut_Click"/>
            </div>

            <!-- Multi-View Content -->
            <div class ="content">
                <asp:MultiView ID="MultiView_Content" runat="server">

                    <!-- Edit Profile View -->
                    <asp:View ID="View_EditProfile" runat="server">
                        <div class="EditProfile">
                            <div class="profile">
                                <asp:Image ID="ProfileImage" CssClass="avatar" runat="server" />
                                <table style="width: 100%;">
                                    <tr>
                                        <td><asp:Label ID="Label_Profile_Username" runat="server" Text=""></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td>Joined On <asp:Label ID="Label_Profile_JoinDate" runat="server" Text=""></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td><asp:Label ID="Label_Profile_AccountStatus" runat="server" Text="Active"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td><asp:Label ID="Label_Profile_AccountRole" runat="server" Text="Member"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                            
                             <div class="profile">
                                 <div class="PersonalDetails">
                                     <h3>Personal Details</h3>
                                     <hr />
                                     <table style="width: 100%;">
                                        <tr>
                                            <td class="auto-style1">First Name:</td>
                                            <td>&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style1">Last Name:</td>
                                            <td>&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style1">Email Address:</td>
                                            <td>&nbsp;</td>
                                        </tr>
                                    </table>
                                 </div>
                                 
                             </div>
                        </div>
                    </asp:View>

                    <!-- Lobbies View -->
                    <asp:View ID="View_Lobbies" runat="server">
                        <div class="Lobbies">
                            <!-- Matthew Blaire: Lobby Display -->
                            <uc:LobbyDisplay runat="server"></uc:LobbyDisplay>
                        </div>
                    </asp:View>

                    <!-- Achievements View -->
                    <asp:View ID="View_Achievements" runat="server">
                        <div class="Achievements">
                            <h2>My Achievements</h2>
                            <p>View the achievements you have earned.</p>

                            <asp:Label ID="Label_Achievements" runat="server"></asp:Label>
                        </div>
                    </asp:View>

                    <!-- Settings View (optional) -->
                                        <!-- Lobbies View -->
                    <asp:View ID="View_Settings" runat="server">
                        <div class="Settings">

                        </div>
                    </asp:View>
                </asp:MultiView>
            </div>
        </div>
       
    </form>
</body>
</html>
