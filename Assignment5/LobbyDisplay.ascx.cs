using Antlr.Runtime.Tree;
using Assignment5.GameSessionServiceReference;
using Assignment6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Player = Assignment5.GameSessionServiceReference.Player;

namespace Assignment5
{
    // By Matthew Blaire
    public partial class LobbyDisplay : System.Web.UI.UserControl
    {

        // Matthew Blaire: Function to conveniently get the matchmaking player ID corresponding to the currenlty logged-in PlayerProfileService user. 
        public int GetCurrentPlayerId()
        {
            GameSessionServiceClient client = new GameSessionServiceClient();
            var context = HttpContext.Current;
            if (!context.User.Identity.IsAuthenticated)
            {
                ShowError("User unauthorized");
                return -1;
            }

            var profileService = new PlayerProfileService();
            PlayerProfile profile = profileService.GetPlayerProfileByUsername(context.User.Identity.Name);
            if (profile == null)
            {
                ShowError("User does not exist in profile service");
                return -1;
            }

            string profileId = profile.PlayerId.ToString();

            // See if there is a saved player id for matchmaking. If there is, and the logged in profile is
            // the same as the saved profile, try to return the matching profile on the game session service
            object savedId = context.Session["MatchmakingId"];

            string savedProfileId = context.Session["MatchmakingProfileId"] as string;

            if (savedId is int && savedProfileId == profileId)
            {
                // the logged in player has a saved matchmaking session
                int savedPlayerId = (int)savedId;
                var player = client.GetPlayer(savedPlayerId);

                if (player != null && player.name == profile.Username)
                {
                    // Saved matchmaking session still exists
                    client.Close();
                    return savedPlayerId;
                }
            }

            // There is no saved session. Register the player using the logged in profile name,
            // making it match the profile service. 
            int result = client.RegisterPlayer(profile.Username);

            context.Session["MatchmakingId"] = result;
            context.Session["MatchmakingProfileId"] = profileId;

            context.Session.Remove("CurrentLobbyId"); // clear any stale lobby

            client.Close();
            return result;
        }

        protected void ShowLobby(Lobby lobby)
        {
            
            if (lobby == null)
            {
                ShowError("Player is not in a lobby.");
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
            RefreshLobby();
        }


        protected void btnTest3_Click(object sender, EventArgs e)
        {
            // quick join

            int playerId = GetCurrentPlayerId();
            GameSessionServiceClient client = new GameSessionServiceClient();

            /*if (playerId == -1)
            {
                // need to also make player id
                int numPlayers = client.GetNumPlayers();
                numPlayers++;

                playerId = client.RegisterPlayer("Human Test Player " + numPlayers);
            }*/
            var lobby = client.QuickJoin(playerId);
            RefreshLobby();
            if (lobby != null && lobby.isValid)
            {
                lblTestFeedback.Text = "Quick joined lobby " + lobby.name;
            }
            client.Close();

        }

        protected void RefreshLobby()
        {
            GameSessionServiceClient client = new GameSessionServiceClient();
            int playerId = GetCurrentPlayerId();
            if (playerId != -1)
            {
                var player = client.GetPlayer(playerId);
                if (player != null)
                {
                    int activeLobby = player.activeLobby;
                    var lobby = client.GetLobby(activeLobby);
                    client.Close();
                    if (lobby != null)
                    {
                        Session["CurrentLobbyId"] = lobby.id;
                    }
                    ShowLobby(lobby);
                }
            }
            else
            {
                ShowError("Please sign out and sign back in.");
            }
        }

        

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshLobby();
        }

        protected void btnLeave_Click(object sender, EventArgs e)
        {
            GameSessionServiceClient client = new GameSessionServiceClient();
            int playerId = GetCurrentPlayerId();
            int activeLobby = client.GetPlayer(playerId).activeLobby;
            var lobby = client.GetLobby(activeLobby);
            
            if (lobby != null)
            {
                client.LeaveLobby(playerId, lobby.id);
                Session.Remove("CurrentLobbyId");
                RefreshLobby();
            }
            else
            {
                ShowError("Not in a lobby, cannot leave.");
            }

            client.Close();
            
        }
    }
}