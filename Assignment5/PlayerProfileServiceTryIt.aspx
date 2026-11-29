<%@ Page Title="Player Profile Service TryIt" Language="C#" AutoEventWireup="true" CodeBehind="PlayerProfileServiceTryIt.aspx.cs" Inherits="TryItApplication.PlayerProfileServiceTryIt" %>   
<head runat="server">
    <title>My ASP .Net application</title>
    <style type="text/css">
         .auto-style1 {
             width: 79px;
         }
         .auto-style2 {
             width: 180px;
         }
         .auto-style3 {
             width: 79px;
             height: 23px;
         }
         .auto-style4 {
             width: 180px;
             height: 23px;
         }
         .auto-style5 {
             height: 23px;
         }
         .auto-style6 {
             height: 23px;
             width: 92px;
         }
         .auto-style7 {
             width: 92px;
         }
        .auto-style9 {
            width: 170px;
        }
        .auto-style10 {
            width: 207px;
        }
        .auto-style11 {
            width: 112px;
        }
     </style>
</head>
 <form id="form1" runat="server">
    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle">Nick Ayers</h1>
            <p class="lead">Try it web application</p>
        </section>

        <div class="row">
                
        <div>
            <table border="1" cellpadding="5" style="width:100%;">
                <tr>
                    <th>Percentage of Overall Contribution</th>
                    <td>Nick Ayers %33.33, Matthew Blaire %33.33, Rob Breier %33.33</td>
                </tr>
                <tr>
                    <th class="auto-style11">Provider Name</th>
                    <th class="auto-style9">Page / Component</th>
                    <th class="auto-style10">Component Description</th>
                    <th>Resources / Methods Used and Location Used</th>
                </tr>
                <tr>
                    <td class="auto-style11">Nick Ayers</td>
                    <td class="auto-style9">PlayerProfileTryIt.aspx (Try it page)</td>
                    <td class="auto-style10">Try it page which allows the user to try the player profile service as well as the password hasher.</td>
                    <td>Resources: Book and lecture videos<br />
                        Location Used: Default page</td>
                </tr>
                 <tr>
                    <td class="auto-style11">Nick Ayers</td>
                    <td class="auto-style9">Hasher DLL</td>
                    <td class="auto-style10">Hashes and verifies text given.<br />
                        string GetHash(string password), bool VerifyHash(string password, string hash)</td>
                    <td>Resources: <a href="https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.hashalgorithm.computehash?view=net-11.0">https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.hashalgorithm.computehash?view=net-11.0</a>
                        <br />
                        <span style="color: rgb(22, 22, 22); font-family: SFMono-Regular, Consolas, &quot;Liberation Mono&quot;, Menlo, Courier, monospace; font-size: 14px; font-style: normal; font-variant-ligatures: normal; font-variant-caps: normal; font-weight: 400; letter-spacing: normal; orphans: 2; text-align: start; text-indent: 0px; text-transform: none; widows: 2; word-spacing: 0px; -webkit-text-stroke-width: 0px; white-space: pre; background-color: rgb(250, 250, 250); text-decoration-thickness: initial; text-decoration-style: initial; text-decoration-color: initial; display: inline !important; float: none;">System.Security.Cryptography</span><br />
                        Location Used: Try it page to hash passwords before sending to service as well as tryit option.</td>
                 </tr>
                  <tr>
                    <td class="auto-style11">Nick Ayers</td>
                    <td class="auto-style9">Player Profile Service</td>
                    <td class="auto-style10">Service used for creating and managing player profiles. Function names, parameters, and return values are listed below.</td>
                    <td>Resources: Chapter 5 of book and Module 12 lecture videos.<br />
                        Location Used: Try it page for testing player profile service. </td>
                 </tr>
            </table>
        </div>
        <div>
            <table border="1" cellpadding="5">
  <tr>
    <th>Service</th>
    <th>Operation</th>
    <th>Parameters</th>
    <th>Returns</th>
  </tr>
  <tr>
    <td rowspan="5">PlayerProfileService</td>
    <td>CreatePlayer</td>
    <td>CreatePlayerRequest</td>
    <td>CreatePlayerProfileResponse</td>
  </tr>
  <tr>
    <td>GetPlayerProfile</td>
    <td>string playerId</td>
    <td>PlayerProfile</td>
  </tr>
  <tr>
    <td style="height: 29px">UpdatePlayerProfile</td>
    <td style="height: 29px">UpdatePlayerProfileRequest</td>
    <td style="height: 29px">PlayerProfile</td>
  </tr>
  <tr>
    <td>DeletePlayer</td>
    <td>string playerId</td>
    <td>bool</td>
  </tr>
  <tr>
    <td>GetAllPlayerProfiles</td>
    <td>(none)</td>
    <td>List&lt;PlayerProfile&gt;</td>
  </tr>
  </table>   
        </div>
            <br />
            Number of Sessions: <asp:Label ID="Label_NumSessions" runat="server" Text="0"></asp:Label>
            <br />
            Password Hasher (DLL)<br />
            Password:
            <asp:TextBox ID="TextBox_PassToHash" runat="server"></asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="Label1" runat="server" Text="Hashed: "></asp:Label>
            <asp:TextBox ID="TextBox_HashedPass" runat="server"></asp:TextBox>
            <asp:Button ID="Button_HashPassword" runat="server" EnableTheming="False" OnClick="Button_HashPassword_Click" Text="Hash Password" />
            <br />
            Verify Password:
            <asp:TextBox ID="TextBox_VerifyPass" runat="server"></asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Verify Hash:
            <asp:TextBox ID="TextBox_VerifyHash" runat="server"></asp:TextBox>
&nbsp;<asp:Button ID="Button_VerifyHash" runat="server" OnClick="Button_VerifyHash_Click" Text="Verify Hash" />
&nbsp;<asp:Label ID="Label_PassedHashVerify" runat="server" Text="Status"></asp:Label>
            :
            <br />
        <br />
        Player Profile Service (SOAP)<br />
        Required Services to run: PlayerProfileService.svc<br />
        URL: https://localhost:44370/PlayerProfileService.svc<br />
        Description: Used for creating, reading/retrieving, updating and deleting player profiles.
        <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Players profiles are saved into a XML file via the player repository.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Paswords are hashed before being sent to service using Password hasher DLL.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Usernames are checked for duplicate entries.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Password, Username, email, and name cannot be empty<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Email is pattern checked.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Error messages are displayed at the bottom when a rule is violated.<br />
        <br />
        <table border="0">
            <tr>
                <td class="auto-style3">
                    First Name:</td>
                <td class="auto-style4">
                    <asp:TextBox ID="TextBox_FirstName" runat="server" style="margin-bottom: 0px"></asp:TextBox>
                </td>
                <td class="auto-style6">Last Name:</td>
                <td colspan="1" class="auto-style5">
                    <asp:TextBox ID="TextBox_LastName" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style3">Username:</td>
                <td class="auto-style4">
                    <asp:TextBox ID="TextBox_Username" runat="server"></asp:TextBox>
                </td>
                <td class="auto-style6">Password:</td>
                <td>
                    <asp:TextBox ID="TextBox_Password" runat="server" TextMode="Password"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">Email:</td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox_Email" runat="server"></asp:TextBox>
                </td>
                <td class="auto-style7">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>Favorite Games: </td>
                <td class="auto-style2">
                    <asp:CheckBoxList ID="CheckBoxList_FavoriteGames" runat="server" Width="444px" OnSelectedIndexChanged="CheckBoxList_FavoriteGames_SelectedIndexChanged" CssClass="checkbox-list">
                        <asp:ListItem>Magic: The Gathering</asp:ListItem>
                        <asp:ListItem>Pokémon</asp:ListItem>
                        <asp:ListItem>Yu-Gi-Oh!</asp:ListItem>
                        <asp:ListItem>One Piece</asp:ListItem>
                    </asp:CheckBoxList>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>Player Bio:</td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox_PlayerBio" runat="server" Height="128px" TextMode="MultiLine" Width="435px"></asp:TextBox>
                </td>
                
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td class="auto-style2">&nbsp;</td>
                <td>
        <asp:Button ID="Button_NewPlayer_Submit" runat="server" Text="Submit" OnClick="Button_NewPlayer_Submit_Click" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                 <td>&nbsp;</td>
            </tr>
        </table>
        <asp:Label ID="Label_PlayerCreateErrors" runat="server" Text="Label" Visible="False"></asp:Label>
        <br />
        <br />
        Player List<br />
        <asp:Table ID="Table_Players" runat="server" GridLines="Both" Height="53px" Width="528px">
        </asp:Table>
        <br />
        Delete Player (Username):&nbsp;
        <asp:TextBox ID="TextBox_DeletePlayer" runat="server"></asp:TextBox>
        <asp:Button ID="Button_DeleteProfile" runat="server" OnClick="Button_DeleteProfile_Click" Text="Delete" />
        <br />
        <br />

        </div>
    </main>
</form>

