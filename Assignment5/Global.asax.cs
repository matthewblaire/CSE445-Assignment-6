using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using Assignment5.GameSessionServiceReference;
using Assignment6;
using Hasher;

namespace Assignment5
{
    public class Global : HttpApplication
    {

        class GamingPortalAppSettings
        {
            public static bool deleteAllOnAppStart = false;
            public static bool bootstrapOnAppStart = false;
        }

        void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            GameSessionServiceClient client = new GameSessionServiceClient();


            // Proof of concept showing that the web app can use the service to fit its needs. 
            if (GamingPortalAppSettings.deleteAllOnAppStart)
            { client.DeleteAll(); }

            // optional bootstrap
            if (GamingPortalAppSettings.bootstrapOnAppStart)
            {
                // If the service has no lobbies, create some test players and create a lobby using one of them
                if (client.GetNumLobbies() == 0)
                {
                    int p1, p2, lobby;
                    p1 = client.RegisterPlayer("Bootstrap Player 1");
                    p2 = client.RegisterPlayer("Bootstrap Player 2"); // player 2 is intentionally registered but unused
                    lobby = client.CreateLobby(p1, "Bootstrap Lobby");
                    
                }
                // If any lobby has exactly one player, create a test player and add it to that lobby
                foreach (Lobby lobby in client.GetAllLobbies_v2())
                {
                    if (lobby.players.Count() == 1)
                    {
                        int p = client.RegisterPlayer("Extra player for lobby \"" + lobby.name + "\"");
                        client.JoinLobby(p, lobby.id);
                    }
                }
            }
            client.Close();
             
        }

        /// <summary>
        /// Runs on Session Start
        /// This task was overlapped and I was assigned this for the Global.asax
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Session_Start(object sender, EventArgs e)
        {
            // Initialize session states
            Session["PlayerId"] = Guid.Empty;

            if (User.Identity.IsAuthenticated)
            {
                var profile = new PlayerProfileService().GetPlayerProfileByUsername(User.Identity.Name);
                if (profile != null)
                    Session["PlayerId"] = profile.PlayerId;
            }

            lock (Application)
            { 
                // If we have a null session count, initialize to 0
                if (Application["SessionCount"] == null)
                    Application["SessionCount"] = 0;

                // Increment session count
                Application["SessionCount"] = (int)Application["SessionCount"] + 1;
            }
        }

        /// <summary>
        /// Runs on Session End
        /// This task was overlapped and I was assigned this for the Global.asax
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Session_End(object sender, EventArgs e)
        {
            // If we have a count, decrement it
            if (Application["SessionCount"] != null)
                Application["SessionCount"] = (int)Application["SessionCount"] - 1;
        }
    }
}