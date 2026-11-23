using Antlr.Runtime.Tree;
using Assignment5.GameSessionServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Assignment5
{
    public partial class LobbyDisplay : System.Web.UI.UserControl
    {

        static Lobby lobby = null;
        static int playerId = -1;
        protected void ShowLobby()
        {
            if (lobby == null)
            {
                ShowError("Player is not in lobby.");
                return;
            }
            mvLobby.ActiveViewIndex = 0;
            Label[] labels = {
                lblPlayer1,
                lblPlayer2,
                lblPlayer3,               
                lblPlayer4 };
            
            
            for (int i = 0; i < labels.Count(); i++)
            {
                if (i < lobby.players.Count())
                {
                    Player p = lobby.players[i];
                    labels[i].Text = p.name;
                }else
                {

                    labels[i].Text = "Slot " + (i + 1);
                }
                
            }
        }
        protected void ShowError(string message)
        {
            mvLobby.ActiveViewIndex = 1;
            lblError.Text = message;
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void btnTest1_Click(object sender, EventArgs e)
        {
            // create a lobby with 3 players in it
            GameSessionServiceClient client = new GameSessionServiceClient();

            int numPlayers, numLobbies, p1, p2, p3;
            numPlayers = client.GetNumPlayers();
            numLobbies = client.GetNumLobbies();
            numPlayers++;
            numLobbies++;
            p1 = client.RegisterPlayer("Test Player " + numPlayers);
            numPlayers++;
            p2 = client.RegisterPlayer("Test Player " + numPlayers);
            numPlayers++;
            p3 = client.RegisterPlayer("Test Player " + numPlayers);

            int l = client.CreateLobby(p1, "Test Lobby " + numLobbies);
            client.JoinLobby(p2, l);
            client.JoinLobby(p3, l);

            Lobby testLobby = client.GetLobby(l);
            lblTestFeedback.Text = "Lobby created: " + testLobby.name; 

            client.Close();
        }

        protected void btnTest2_Click(object sender, EventArgs e)
        {
            // give yourself a player identity
            GameSessionServiceClient client = new GameSessionServiceClient();
            int numPlayers = client.GetNumPlayers();
            numPlayers++;
            string name = "Human Test Player " + numPlayers;
            playerId = client.RegisterPlayer(name);

            lobby = client.GetLobby(client.GetPlayer(playerId).activeLobby);
            ShowLobby();
            lblTestFeedback.Text = "Now registered as " + name;
            client.Close();
        }

        protected void btnTest3_Click(object sender, EventArgs e)
        {
            // quick join
            
            GameSessionServiceClient client = new GameSessionServiceClient();

            if (playerId == -1)
            {
                // need to also make player id
                int numPlayers = client.GetNumPlayers();
                numPlayers++;

                playerId = client.RegisterPlayer("Human Test Player " + numPlayers);
            }
            

            lobby = client.QuickJoin(playerId);
            ShowLobby();
            lblTestFeedback.Text = "Quick joined lobby " + lobby.name;
            client.Close();

        }

        protected void RefreshLobby()
        {
            if (lobby == null)
            {
                return;
            }
            GameSessionServiceClient client = new GameSessionServiceClient();
            lobby = client.GetLobby(lobby.id);
            client.Close();
            ShowLobby();
        }

        protected void btnTest4_Click(object sender, EventArgs e)
        {
            // test player quick join
            GameSessionServiceClient client = new GameSessionServiceClient();

            
                int numPlayers = client.GetNumPlayers();
                    numPlayers++;
            string name = "Test Player " + numPlayers;
                int pId = client.RegisterPlayer(name);

            lblTestFeedback.Text = name + " was created with ID " + pId + ".";

            client.QuickJoin(pId);
            RefreshLobby();

            client.Close();
        }

        protected void btnTest5_Click(object sender, EventArgs e)
        {
            GameSessionServiceClient client = new GameSessionServiceClient();
            client.DeleteAll();
            playerId = -1;
            lobby = null;
            client.Close();
            lblTestFeedback.Text = "All lobbies and players deleted";
            ShowLobby();
        }
    }
}