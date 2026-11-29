<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="Assignment5.Staff" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Staff Dashboard</title>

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
            padding-left: 20px;
            background-color: #EEEEEE;
            min-height: 500px;
        }

        .sidebar {
            width: 150px;
            min-height: 500px;
            flex-shrink: 0;
            display: flex;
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
            white-space: normal;
            line-height: 1.3;
        }

        .sidebar .Nav_Btn:hover,
        .sidebar .Nav_Btn.active {
            background: #007acc;
            color: white;
        }

        .success-message {
            color: green;
        }

        .error-message {
            color: red;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <!-- Top Navigation -->
<nav>
    <ul>
        <li><a href="Default.aspx">Home</a></li>
        <li><a href="Member.aspx">Member Page</a></li>
        <li><a href="Staff.aspx">Staff Page</a></li>
    </ul>
</nav>

<h1>Staff Dashboard</h1>

<!-- Sidebar and MultiView Content Container -->
<div class="content_container">

    <!-- Sidebar -->
    <div class="sidebar">

        <asp:Button ID="btnDashboard" runat="server"
            Text="Dashboard"
            CssClass="Nav_Btn"
            OnClick="btnDashboard_Click" />

        <asp:Button ID="btnUsers" runat="server"
            Text="User Management"
            CssClass="Nav_Btn"
            OnClick="btnUsers_Click" />

        <asp:Button ID="btnAchievements" runat="server"
            Text="Achievement Management"
            CssClass="Nav_Btn"
            OnClick="btnAchievements_Click" />

        <asp:Button ID="btnLobbies" runat="server"
            Text="Lobby Management"
            CssClass="Nav_Btn"
            OnClick="btnLobbies_Click" />

        <asp:Button ID="btnLogOut" runat="server"
            Text="Log Out"
            CssClass="Nav_Btn"
            OnClick="btnLogOut_Click" />

    </div>

    <!-- Main Content -->
    <div class="content">

        <asp:MultiView ID="MultiView_Staff" runat="server">

            <asp:View ID="View_Dashboard" runat="server">
                <h2>Dashboard</h2>
                <p>Welcome to the Staff Dashboard.</p>
            </asp:View>

            <asp:View ID="View_Users" runat="server">
                <h2>User Management</h2>

                <!-- Member Management -->
                <h3>Member Management</h3>
                <asp:Label ID="Label_Users" runat="server"></asp:Label>
                <br /><br />

                <asp:GridView ID="GridView_Users" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="PlayerId"
                    OnRowCommand="GridView_Users_RowCommand"
                    EmptyDataText="No registered users found.">

                    <Columns>
                        <asp:BoundField DataField="Username" HeaderText="Username" />
                        <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                        <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Role" HeaderText="Role" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="RegisterDate"
                            HeaderText="Registration Date"
                            DataFormatString="{0:MM/dd/yyyy}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="Button_DeletePlayer" runat="server"
                                    Text="Delete Player"
                                    CommandName="DeletePlayer"
                                    CommandArgument='<%# Eval("PlayerId") %>'
                                    OnClientClick="return confirm('Are you sure you want to delete this player?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>

                <!-- Staff Management -->
                <h3>Staff Management</h3>

                <asp:Label ID="Label_Staff" runat="server"></asp:Label>
                <br /><br />

                <asp:GridView ID="GridView_Staff" runat="server"
                    AutoGenerateColumns="False"
                    EmptyDataText="No staff members found.">

                    <Columns>
                        <asp:BoundField DataField="Username" HeaderText="Username" />
                    </Columns>
                </asp:GridView>

                <br />

                <details>
                    <summary>
                        <h3 style="display: inline;">Create Staff Account</h3>
                    </summary>

                    <div>
                        <asp:Label runat="server"
                            AssociatedControlID="TextBox_StaffUsername"
                            Text="Username:" />
                        <br />
                        <asp:TextBox ID="TextBox_StaffUsername" runat="server" />
                        <br /><br />

                        <asp:Label runat="server"
                            AssociatedControlID="TextBox_StaffPassword"
                            Text="Password:" />
                        <br />
                        <asp:TextBox ID="TextBox_StaffPassword"
                            runat="server"
                            TextMode="Password" />
                        <br /><br />

                        <asp:Label runat="server"
                            AssociatedControlID="TextBox_ConfirmStaffPassword"
                            Text="Confirm Password:" />
                        <br />
                        <asp:TextBox ID="TextBox_ConfirmStaffPassword"
                            runat="server"
                            TextMode="Password" />
                        <br /><br />

                        <asp:Button ID="Button_CreateStaff"
                            runat="server"
                            Text="Create Staff Account"
                            OnClick="Button_CreateStaff_Click" />

                        <br /><br />

                        <asp:Label ID="Label_CreateStaff" runat="server" />
                    </div>
                </details>
            </asp:View>

            <asp:View ID="View_Achievements" runat="server">
                <h2>Achievement Management</h2>

                <details open>
                    <summary>
                        <h3 style="display: inline;">Available Achievements</h3>
                    </summary>

                    <div>


                     <asp:Label ID="Label_Achievements" runat="server"></asp:Label>

                    <asp:GridView ID="GridView_Achievements" runat="server"
                        AutoGenerateColumns="False"
                        EmptyDataText="No achievements found."
                        OnRowCommand="GridView_Achievements_RowCommand">

                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" />
                            <asp:BoundField DataField="Name" HeaderText="Achievement" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                            <asp:BoundField DataField="Points" HeaderText="Points" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:Button ID="Button_DeleteAchievement" runat="server"
                                        Text="Delete Achievement"
                                        CommandName="DeleteAchievement"
                                        CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('Are you sure you want to delete this achievement?');" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                    </asp:GridView>
                    </div>
                </details>

                 <hr /> <hr />

                <details>
                    <summary>
                        <h3 style="display: inline;">Create New Achievement</h3>
                    </summary>

                    <div>
                        <asp:Label ID="Label_NewAchievementName" runat="server"
                            Text="Achievement Name:" />
                        <br />
                        <asp:TextBox ID="TextBox_AchievementName" runat="server" />
                        <br /><br />

                        <asp:Label ID="Label_NewAchievementDescription" runat="server"
                            Text="Description:" />
                        <br />
                        <asp:TextBox ID="TextBox_AchievementDescription" runat="server"
                            TextMode="MultiLine" Rows="3" />
                        <br /><br />

                        <asp:Label ID="Label_NewAchievementPoints" runat="server"
                            Text="Points:" />
                        <br />
                        <asp:TextBox ID="TextBox_AchievementPoints" runat="server" />
                        <br /><br />

                        <asp:Button ID="Button_AddAchievement" runat="server"
                            Text="Add Achievement"
                            OnClick="Button_AddAchievement_Click" />

                        <br /><br />

                           <asp:Label ID="Label_AddAchievementResult" runat="server" />
                    </div>
                </details>

                <hr />

                <hr />

                 <details>
                 <summary>
                     <h3 style="display: inline;">Award Achievements</h3>
                 </summary>

                <div>
                    <asp:Label ID="Label_SelectPlayer" runat="server"
                        Text="Select Player:" />
                    <br />

                    <asp:DropDownList ID="DropDownList_Players" runat="server"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="-- Select a Player --" Value="" />
                    </asp:DropDownList>

                    <br /><br />

                    <asp:Label ID="Label_SelectAchievement" runat="server"
                        Text="Select Achievement:" />
                    <br />

                    <asp:DropDownList ID="DropDownList_Achievements" runat="server"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="-- Select an Achievement --" Value="" />
                    </asp:DropDownList>

                    <br /><br />

                    <asp:Button ID="Button_AwardAchievement" runat="server"
                        Text="Award Achievement"
                        OnClick="Button_AwardAchievement_Click" />

                    <br /><br />

                    <asp:Label ID="Label_AwardAchievementResult" runat="server" />
                </div>
                </details>

                <hr />            
            </asp:View>

            <asp:View ID="View_Lobbies" runat="server">
                <h2>Lobby Management</h2>
                <p>View active game sessions.</p>
            </asp:View>

        </asp:MultiView>
           </div>
        </div>

    </form>
</body>
<</html>
