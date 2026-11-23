using Assignment5.GameSessionServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace Assignment5
{
    public class Global : HttpApplication
    {

        class GamingPortalAppSettings
        {
            public static bool deleteAllOnAppStart = true;
            public static bool bootstrapOnAppStart = true;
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

  


    }
}