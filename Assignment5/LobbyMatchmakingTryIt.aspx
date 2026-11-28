<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LobbyMatchmakingTryIt.aspx.cs" Inherits="Assignment5.LobbyMatchmakingTryIt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
                    <p>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Default.aspx">Home</asp:HyperLink>
                    </p>
            
                    Expanded
            Lobby Manager testing (from assignment 3 and 5)<br />
        <asp:Button ID="btnTest1" runat="server" Text="Create a test lobby with 3/4 players" OnClick="btnTest1_Click" />
<asp:Button ID="btnTest4" runat="server" Text="Create a new test player and make them quick join" OnClick="btnTest4_Click"/>
<asp:Button ID="btnTest5" runat="server" Text="Delete All Lobbies and Players" OnClick="btnTest5_Click" />
            <br />
        <asp:Label ID="lblTestFeedback" runat="server" Text=""></asp:Label>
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
        </div>
    </form>
</body>
</html>
