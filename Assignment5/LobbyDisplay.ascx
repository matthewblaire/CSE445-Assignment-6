<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LobbyDisplay.ascx.cs" Inherits="Assignment5.LobbyDisplay" %>
<!-- Matthew Blaire: reusable lobby user control -->

<asp:Panel ID="Panel1" runat="server" BorderStyle="Solid">

    <asp:Label ID="Label1" runat="server" Text="Lobbies & Matchmaking" Font-Size="XX-Large"></asp:Label>
<br />
<asp:Label ID="lblTestFeedback" runat="server" Text="To join the first existing lobby with available space or create a new lobby if none are available, press Quick Join"></asp:Label>
<br />
<asp:Button ID="btnTest3" runat="server" Text="Quick Join" OnClick="btnTest3_Click" />
    &nbsp;<asp:Button ID="btnRefresh" runat="server" Text="Refresh" OnClick="btnRefresh_Click" />
    &nbsp;<asp:Button ID="btnLeave" runat="server" Text="Leave" OnClick="btnLeave_Click"  />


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
           
            



           
            


            
