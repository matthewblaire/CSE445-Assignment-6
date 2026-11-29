﻿<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment5._Default" %>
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
    </style>

</head>
<body>
    <form id="form1" runat="server">
                <!-- Page Links-->
        <nav>
            <ul>
                <li><asp:HyperLink ID="HyperLink0" runat="server" CssClass="Nav_Btn" NavigateUrl="~/Member.aspx">Home</asp:HyperLink></li>
                <li><asp:HyperLink ID="HyperLink1" runat="server" CssClass="Nav_Btn" NavigateUrl="~/Member.aspx">Member Page</asp:HyperLink></li>
                <li><asp:HyperLink ID="HyperLink2" runat="server" CssClass="Nav_Btn" NavigateUrl="~/Staff.aspx">Staff Page</asp:HyperLink></li>
            </ul>
        </nav>
        <div>
            
            <asp:Label ID="lblTop" runat="server" Font-Names="Arial" Text="Gaming Portal" Font-Size="XX-Large"></asp:Label>
            <br />
            
&nbsp;
            
            <br />
            Gaming Portal allows users to create a player/member account with their personal information. Once a user has an account, they can use it to create or join
            game lobbies on the member page. They can also edit their account information on the same page.
            <br />
           Staff can manage user accounts on the Staff page.
            <br />
            <br />
            Note: Staff accounts can only access the Staff page and cannot access the Member page. The "TA : Cse445!" account is a Staff account. <br />
            To test the Member page content, you will need to log out of the TA account and create a Member/Player account with a unique username. 
            <br /><br />
            Click on the link to the member page and create an account to try it out..<br />
            <br />
            <asp:Table ID="Table1" runat="server" CellPadding="5" GridLines="Both">
                <asp:TableRow>
                    <asp:TableHeaderCell Wrap="True" ColSpan="4">Application and Components Summary Table</asp:TableHeaderCell>
   
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableHeaderCell Wrap="True" ColSpan="4">Percentage of overall contribution: Matthew Blaire: 33%, Nick Ayers: 33%, Rob Breier: 33%</asp:TableHeaderCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableHeaderCell>Provider</asp:TableHeaderCell>
                    <asp:TableHeaderCell>Component</asp:TableHeaderCell>
                    <asp:TableHeaderCell>Description</asp:TableHeaderCell>
                    <asp:TableHeaderCell>TryIt</asp:TableHeaderCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>LobbyDisplay.ascx</asp:TableCell>
                    <asp:TableCell>Reusable data display user control. Displays lobby occupancy and exposes both user and testing functions.</asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink4" runat="server" NavigateUrl="~/Member.aspx">Member page, Lobbies section</asp:HyperLink></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>GameSessionService.svc (WSDL) <br />int RegisterPlayer(string name);<br />
                        int CreateLobby(int playerId, string lobbyName);<br />
                        bool JoinLobby(int playerId, int lobbyId);<br />
                        bool LeaveLobby(int playerId, int lobbyId);<br />
                        string GetAllLobbies(); <br />
                        string GetPlayerStatus(int playerId); <br />
                        Player GetPlayer(int playerId); <br />
                        Lobby GetLobby(int lobbyId); <br />
                        int GetNumPlayers(); <br />
                        int GetNumLobbies(); <br />
                        List<Lobby> GetAllLobbies_v2(); <br />
                        List<Player> GetAllPlayers(); <br />
                        Lobby QuickJoin(int playerId); <br />
                        void DeleteAll(); 

                            
                    </asp:TableCell>
                    <asp:TableCell>Player, lobby, and basic matchmaking management service. <br />Registers a player and gives them an id<br />
                        creates a lobby and moves the player into it if they exist. otherwise creates an empty lobby<br />
                        moves the player from their old lobby into this lobby if there is room. lobbies hold up to 4 players<br />
                        removes the player from the lobby and clears their active lobby<br />
                        gets all the lobbies and the players in each one <br />
                        checks which lobby the player is in <br />
                        Get the server representation of the player with this ID <br />
                        Get the server representation of the lobby with this ID <br />
                        Get number of players <br />
                        Get number of lobbies <br />
                        Get list of all lobbies on service <br />
                        Get list of all players on service <br />
                        Find and join the first available lobby <br />
                        Delete all lobbies and players from service (DEBUG) <br />
                            </asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/LobbyMatchmakingTryIt.aspx">TryIt</asp:HyperLink></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>Global.asax</asp:TableCell>
                    <asp:TableCell>Application_Start event handler which can optionally clear and/or bootstrap active lobbies and players using GameSessionService. To test this, create some lobbies then restart the web app to see it automatically clear and bootstrap the GamingSessionService.</asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="~/Default.aspx">TryIt</asp:HyperLink></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>Forms Authentication</asp:TableCell>
                    <asp:TableCell>Authenticate Member / Staff accounts using Forms Authentication. Automatically redirect
                        unauthenticated users to Login.aspx and restricts Member.aspx and Staff.aspx to their corresponding account types.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink6" runat="server" NavigateUrl="~/Login.aspx">Login.aspx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink7" runat="server" NavigateUrl="~/CreateAccount.aspx">CreateAccount.aspx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink8" runat="server" NavigateUrl="~/Member.aspx">Member.aspx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="~/Staff.aspx">Staff.aspx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>XMLStaffRepository.cs</asp:TableCell>
                    <asp:TableCell>Reads staff credentials from Staff.xml for login, and identifies staff usernames for authorization purposes.</asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink10" runat="server" NavigateUrl="~/Login.aspx">Login.aspx <p></p> Log in as TA / Cse445!</asp:HyperLink></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>Session State (Lobby & Matchmaking)</asp:TableCell>
                    <asp:TableCell>Stores authenticated User's matchmaking player Id and corresponding profile for per-session identity.</asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink11" runat="server" NavigateUrl="~/Member.aspx">Member.aspx, Lobbies view</asp:HyperLink> <p>Quick Join to automatically join an active lobby or create one if none exist. Refresh to get an updated view of your lobby/status.</p></asp:TableCell>
                </asp:TableRow>

                <asp:TableRow>
                    <asp:TableCell>Nick Ayers</asp:TableCell>
                    <asp:TableCell>Player Profile Service</asp:TableCell>
                    <asp:TableCell>
                        PlayerProfileService with CreatePlayer, GetPlayerProfile, GetPlayerProfileByUsername,
                        UpdatePlayerProfile, DeletePlayerById, DeletePlayerByUsername, VerifyPassById,
                        VerifyPassByUsername, UpdatePasswordById, and GetAllPlayerProfiles. Validates email format and
                        uniqueness.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_Svc" runat="server" NavigateUrl="~/PlayerProfileService.svc">PlayerProfileService.svc</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink_Svc_Tryit" runat="server" NavigateUrl="~/PlayerProfileServiceTryIt.aspx">PlayerProfileServiceTryIt.aspx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>

                <asp:TableRow>
                    <asp:TableCell>Nick Ayers</asp:TableCell>
                    <asp:TableCell>XML Player Repository</asp:TableCell>
                    <asp:TableCell>
                        XMLPlayerRepository implementing IPlayerRepository. Reads/writes Member.xml.
                        Atomic save via temp file + File.Replace. In-memory Dictionary cache. Supports Add, Get, Update,
                        Delete.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_XML" runat="server" NavigateUrl="~/App_Data/Member.xml">Member.xml</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink12" runat="server" NavigateUrl="~/PlayerProfileServiceTryIt.aspx">PlayerProfileServiceTryIt.aspx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>

                <asp:TableRow>
                    <asp:TableCell>Nick Ayers</asp:TableCell>
                    <asp:TableCell>Password Hasher (DLL)</asp:TableCell>
                    <asp:TableCell>
                        PasswordHasher class providing GetHash and VerifyHash methods. Used by both the player profile service and the login page for secure password storage.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_Hasher" runat="server" NavigateUrl="~/Login.aspx">Login.aspx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink13" runat="server" NavigateUrl="~/PlayerProfileServiceTryIt.aspx">PlayerProfileServiceTryIt.aspx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Nick Ayers</asp:TableCell>
                    <asp:TableCell>Session State</asp:TableCell>
                    <asp:TableCell>
                        Saves session state PlayerId in Global.asax for user with Member Form.
                    </asp:TableCell>
                    <asp:TableCell>
                        Global.asax
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Nick Ayers</asp:TableCell>
                    <asp:TableCell>Member Page (Profile & Account Settings)</asp:TableCell>
                    <asp:TableCell>
                        Member.aspx with CSS styling, navigation bar, sidebar with MultiView (Lobbies, Profile, Account Settings).
                        Profile view displays player info. Personal Details section with Edit/Save toggle (UpdatePanel partial postback).
                        Password change functionality in Account Settings.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_Member" runat="server" NavigateUrl="~/Member.aspx">Member.aspx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Nick Ayers</asp:TableCell>
                    <asp:TableCell>Page Styling (CSS)</asp:TableCell>
                    <asp:TableCell>
                        CSS styling for Default.aspx, Login.aspx, Member.aspx and CreateAccount.aspx. Flexbox layouts, centered form, color scheme across all pages.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_Default" runat="server" NavigateUrl="~/Default.aspx">Default.aspx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink_Login" runat="server" NavigateUrl="~/Login.aspx">Login.aspx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink_Create" runat="server" NavigateUrl="~/CreateAccount.aspx">CreateAccount.aspx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Robert Breier</asp:TableCell>
                    <asp:TableCell>Achievement Service (AchievementService.asmx)</asp:TableCell>
                    <asp:TableCell>
                        XML-based achievement management service. Supports retrieving all achievements,
                        retrieving a player's earned achievements, creating achievements, awarding
                        achievements to players, and deleting achievements that have not yet been awarded to players.
                        Stores achievement definitions and player achievement records in separate XML files (Achievements.xml
                        and PlayerAchievements.xml respectively)
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_AchievementService" runat="server"
                            NavigateUrl="~/AchievementService.asmx">AchievementService.asmx</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink_AchievementPage" runat="server"
                            NavigateUrl="~/Staff.aspx">Staff.aspx, Achievement Management</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Robert Breier</asp:TableCell>
                    <asp:TableCell>Staff Management (Staff.aspx)</asp:TableCell>
                    <asp:TableCell>
                        Staff account and user management interface. Displays registered players and staff members.
                        Allows staff to delete player accounts and create additional staff accounts.
                        Validates account information and password confirmation, hashes passwords before storage,
                        and refreshes the staff list after account creation.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_StaffManagement" runat="server"
                            NavigateUrl="~/Staff.aspx">Staff.aspx, User Management</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Robert Breier</asp:TableCell>
                    <asp:TableCell>Achievement Management (Staff.aspx)</asp:TableCell>
                    <asp:TableCell>
                        Allows staff to view available achievements, create new achievements,
                        and award achievements to players. Supports achievement deletion when
                        the achievement has not already been awarded. Displays achievement
                        descriptions, point values, and player achievement information.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_AchievementManagement" runat="server"
                            NavigateUrl="~/Staff.aspx">Staff.aspx, Achievement Management</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Robert Breier</asp:TableCell>
                    <asp:TableCell>Member Achievements (Member.aspx)</asp:TableCell>
                    <asp:TableCell>
                        Member-facing achievement display. Allows members to view their earned
                        achievements, including achievement names, descriptions, and points.
                        Retrieves achievement information through the Achievement Service.
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:HyperLink ID="HyperLink_MemberAchievements" runat="server"
                            NavigateUrl="~/Member.aspx">Member.aspx, Member Achievements</asp:HyperLink>
                        <p></p>
                        <asp:HyperLink ID="HyperLink_MemberAchievementService" runat="server"
                            NavigateUrl="~/AchievementService.asmx">AchievementService.asmx</asp:HyperLink>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <br />
            <br />
        </div>
       
    </form>
</body>
</html>