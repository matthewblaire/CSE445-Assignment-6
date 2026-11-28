using Assignment5.GameSessionServiceReference;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void btnRegisterPlayer_Click(object sender, EventArgs e)
        {
            GameSessionServiceClient client = new GameSessionServiceClient();
            int result = client.RegisterPlayer(TxtRegisterPlayerName.Text);

            client.Close();

            lblRegisterPlayer.Text = "Player (name: " + TxtRegisterPlayerName.Text + ") registered with ID " + result;
        }

        protected void btnCreateLobby_Click(object sender, EventArgs e)
        {
            if (TxtCreateLobbyPlayerID.Text.Length == 0 || TxtCreateLobbyLobbyName.Text.Length == 0)
            {
                lblCreateLobby.Text = "Make sure you have entered something for both player id and lobby name";
                return;
            }

            GameSessionServiceClient client = new GameSessionServiceClient();
            int result = client.CreateLobby(int.Parse(TxtCreateLobbyPlayerID.Text), TxtCreateLobbyLobbyName.Text);

            lblCreateLobby.Text = "Lobby (name: " +(TxtCreateLobbyLobbyName.Text) + ") created with ID " + result;
            client.Close();
        }

        protected void btnGetAllLobbies_Click(object sender, EventArgs e)
        {
            GameSessionServiceClient client = new GameSessionServiceClient();

            lblGetAllLobbies.Text = client.GetAllLobbies();

            client.Close();

            
        }

        protected void btnJoinLobby_Click(object sender, EventArgs e)
        {
            if (TxtJoinLobbyLobbyID.Text.Length == 0 || TxtJoinLobbyPlayerID.Text.Length == 0)
            {
                lblJoinLobby.Text = "Make sure you have entered something for both player id and lobby id";
                return;
            }

            GameSessionServiceClient client = new GameSessionServiceClient();

            bool result = client.JoinLobby(int.Parse(TxtJoinLobbyPlayerID.Text), int.Parse(TxtJoinLobbyLobbyID.Text));

            client.Close();

            lblJoinLobby.Text = result ? "Success!" : "Fail :(";
        }

        protected void btnLeaveLobby_Click(object sender, EventArgs e)
        {
            if (TxtLeaveLobbyLobbyID.Text.Length == 0 || TxtLeaveLobbyPlayerID.Text.Length == 0)
            {
                lblLeaveLobby.Text = "Make sure you have entered something for both player id and lobby id";
                return;
            }

            GameSessionServiceClient client = new GameSessionServiceClient();

            bool result = client.LeaveLobby(int.Parse(TxtLeaveLobbyPlayerID.Text), int.Parse(TxtLeaveLobbyLobbyID.Text));
            
            client.Close();

            lblLeaveLobby.Text = result ? "Success!" : "Fail :(";
        }

        protected void btnGetPlayerStatus_Click(object sender, EventArgs e)
        {
            if (txtGetPlayerStatus.Text.Length == 0)
            {
                lblPlayerStatus.Text = "Make sure you have entered something for player id";
                return;
            }

           

            GameSessionServiceClient client = new GameSessionServiceClient();

            lblPlayerStatus.Text = client.GetPlayerStatus(int.Parse(txtGetPlayerStatus.Text));
            client.Close();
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


            client.Close();
        }

        protected void btnTest5_Click(object sender, EventArgs e)
        {
            GameSessionServiceClient client = new GameSessionServiceClient();
            client.DeleteAll();
            Session.Remove("MatchmakingId");
            Session.Remove("MatchmakingProfileId");
            Session.Remove("CurrentLobbyId");

            client.Close();
            lblTestFeedback.Text = "All lobbies and players in game session service deleted";

        }
    }
}