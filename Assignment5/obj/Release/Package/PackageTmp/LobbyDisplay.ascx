<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LobbyDisplay.ascx.cs" Inherits="Assignment5.LobbyDisplay" %>


<asp:Panel ID="Panel1" runat="server" BorderStyle="Solid">

    <asp:Label ID="Label1" runat="server" Text="Lobby Display (User Control) and Tester Controls" Font-Size="XX-Large"></asp:Label>
<br />
<asp:Label ID="lblTestFeedback" runat="server" Text="To join a lobby, give yourself a player identity then click quick join."></asp:Label>
<br />
<asp:Button ID="btnTest1" runat="server" Text="Create a test lobby with 3/4 players" OnClick="btnTest1_Click" />
<asp:Button ID="btnTest2" runat="server" Text="Give yourself a new player identity" OnClick="btnTest2_Click" />
<asp:Button ID="btnTest3" runat="server" Text="Quick Join (Join the first existing lobby with available space, creating a new lobby if none available)" OnClick="btnTest3_Click" />
<asp:Button ID="btnTest4" runat="server" Text="Create a new test player and make them quick join" OnClick="btnTest4_Click"/>


<br />
<asp:Button ID="btnTest5" runat="server" Text="Delete All Lobbies and Players" OnClick="btnTest5_Click" />


<br />
<asp:MultiView ID="mvLobby" runat="server">
    <asp:View ID="View1" runat="server">
        <asp:Panel ID="Panel2" runat="server" HorizontalAlign="Center" Width="150px">
                <asp:Label ID="lblPlayer1" runat="server" Text="Slot 1"></asp:Label>
        </asp:Panel>
        <asp:Panel ID="Panel3" runat="server" HorizontalAlign="Center" Width="150px">
                <asp:Label ID="lblPlayer2" runat="server" Text="Slot 2"></asp:Label>
        </asp:Panel>
        <asp:Panel ID="Panel4" runat="server" HorizontalAlign="Center" Width="150px">
                <asp:Label ID="lblPlayer3" runat="server" Text="Slot 3"></asp:Label>
        </asp:Panel>
        <asp:Panel ID="Panel5" runat="server" HorizontalAlign="Center" Width="150px">
                <asp:Label ID="lblPlayer4" runat="server" Text="Slot 4"></asp:Label>
        </asp:Panel>
    </asp:View>
    <asp:View ID="ErrorView" runat="server">
        <asp:Label ID="lblError" runat="server" Text="Player does not exist or is not in a lobby"></asp:Label>
    </asp:View>

</asp:MultiView>

</asp:Panel>
           
            



           
            


            
