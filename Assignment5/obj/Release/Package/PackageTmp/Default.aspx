<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment5._Default" %>
<%@ Register Src="~/LobbyDisplay.ascx" TagPrefix="uc" TagName="LobbyDisplay" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            
            <asp:Label ID="lblTop" runat="server" Font-Names="Arial" Text="Gaming Portal - Matchmaking" Font-Size="XX-Large"></asp:Label>
            <br />
            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Member.aspx">Member Page</asp:HyperLink>
&nbsp;
            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Staff.aspx">Staff Page</asp:HyperLink>
            <br />
            Gaming portal allows players to find existing game lobbies fast using the Quick Join button. Quick Join is a proof of concept for matchmaking that can be further expanded.
            <br />
            Use the user control below to test the lobby and matchmaking service.<br />
            <br />
            <asp:Table ID="Table1" runat="server" CellPadding="5" GridLines="Both">
                <asp:TableRow>
                    <asp:TableHeaderCell>Provider</asp:TableHeaderCell>
                    <asp:TableHeaderCell>Component</asp:TableHeaderCell>
                    <asp:TableHeaderCell>Description</asp:TableHeaderCell>
                    <asp:TableHeaderCell>TryIt</asp:TableHeaderCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>LobbyDisplay.ascx</asp:TableCell>
                    <asp:TableCell>Reusable data display user control. Displays lobby occupancy.</asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink4" runat="server" NavigateUrl="~/Default.aspx">TryIt</asp:HyperLink></asp:TableCell>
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
                        void DeleteAll(); <br />
                        void PlayerSessionStarted(); <br />
                        int GetPlayerSessionsSinceLastRestart(); 
                            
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
                        Called when a new session is started, counts sessions started while service alive <br />
                        Get sessions started while service alive 
                            </asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/Default.aspx">TryIt</asp:HyperLink></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>Matthew Blaire</asp:TableCell>
                    <asp:TableCell>Global.asax</asp:TableCell>
                    <asp:TableCell>Session_Start event handler which calls out to GameSessionService to count new user sessions. The "Player Sessions Since Last Restart" value should increase each time this page is loaded by a fresh session (such as incognito)</asp:TableCell>
                    <asp:TableCell><asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="~/Default.aspx">TryIt</asp:HyperLink></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Player Sessions Since Last Restart: "></asp:Label> <asp:Label ID="lblPlayerSessions" runat="server" Text="loading..."></asp:Label>
            <br />
            <br />
            <uc:LobbyDisplay runat="server"></uc:LobbyDisplay>
        </div>
        <p>
            &nbsp;</p>

                    Expanded
            Lobby Manager testing (from assignment 3)<br />
            <br />
&nbsp;&nbsp;&nbsp; Register player<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Registers a player and returns their player ID.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; int RegisterPlayer(string name)<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Name:
            <asp:TextBox ID="TxtRegisterPlayerName" runat="server" Height="16px"></asp:TextBox>
            <asp:Button ID="btnRegisterPlayer" runat="server" Text="Register Player" OnClick="btnRegisterPlayer_Click" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Result:
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblRegisterPlayer" runat="server" Text=""></asp:Label>
            <br />
            <br />
&nbsp;&nbsp;&nbsp; Create Lobby<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Creates a lobby and puts the player in it if they exist. Returns the new lobby ID.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; int CreateLobby(int playerId, string lobbyName)<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Player ID:
            <asp:TextBox ID="TxtCreateLobbyPlayerID" runat="server"></asp:TextBox>
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Lobby Name:
            <asp:TextBox ID="TxtCreateLobbyLobbyName" runat="server"></asp:TextBox>
            <asp:Button ID="btnCreateLobby" runat="server" Text="Create Lobby" OnClick="btnCreateLobby_Click" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Result:<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblCreateLobby" runat="server" Text=""></asp:Label>
            <br />
&nbsp;&nbsp;&nbsp; Join Lobby<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Moves a player into a lobby if there is room and returns whether it worked.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; bool JoinLobby(int playerId, int lobbyId)<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Player ID
            <asp:TextBox ID="TxtJoinLobbyPlayerID" runat="server"></asp:TextBox>
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Lobby ID
            <asp:TextBox ID="TxtJoinLobbyLobbyID" runat="server"></asp:TextBox>
            <asp:Button ID="btnJoinLobby" runat="server" Text="Join Lobby" OnClick="btnJoinLobby_Click" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Result:<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblJoinLobby" runat="server" Text=""></asp:Label>
            <br />
&nbsp;&nbsp;&nbsp; Leave Lobby<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Removes a player from a lobby and returns whether it worked.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; bool LeaveLobby(int playerId, int lobbyId)<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Player ID
            <asp:TextBox ID="TxtLeaveLobbyPlayerID" runat="server"></asp:TextBox>
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Lobby ID
            <asp:TextBox ID="TxtLeaveLobbyLobbyID" runat="server"></asp:TextBox>
            <asp:Button ID="btnLeaveLobby" runat="server" Text="Leave Lobby" OnClick="btnLeaveLobby_Click" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Result:<br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblLeaveLobby" runat="server" Text=""></asp:Label>
            <br />
&nbsp;&nbsp;&nbsp; GetAllLobbies<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Returns all the lobby names, IDs, and players. No inputs are needed.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; string GetAllLobbies()<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
            <asp:Button ID="btnGetAllLobbies" runat="server" Text="Get All Lobbies" OnClick="btnGetAllLobbies_Click" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Result:<br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblGetAllLobbies" runat="server" Text=""></asp:Label>
            <br />
&nbsp;&nbsp;&nbsp; GetPlayerStatus<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Returns which lobby a player is in, or says they are not in a lobby or do not exist.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; string GetPlayerStatus(int playerId)<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Player ID 
            <asp:TextBox ID="txtGetPlayerStatus" runat="server"></asp:TextBox>
            <asp:Button ID="btnGetPlayerStatus" runat="server" Text="Get Player Status" OnClick="btnGetPlayerStatus_Click" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Result: <br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblPlayerStatus" runat="server" Text=""></asp:Label>
            <br />
            <br />
    </form>
</body>
</html>
