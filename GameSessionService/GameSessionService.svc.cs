using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;



namespace GameSessionService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class GameSessionService : IGameSessionService
    {
        private static int nextPlayerId = 0;
        private static int nextLobbyId = 0;
        private static int maxPlayersInLobby = 4;
        private int getNextPlayerId()
        {
            nextPlayerId++;
            return nextPlayerId;
        }


        private int getNextLobbyId()
        {
            nextLobbyId++;
            return nextLobbyId;
        }
        

        private static Dictionary<int, Player> players = new Dictionary<int, Player>();



        private static Dictionary<int, Lobby> lobbies = new Dictionary<int, Lobby>();

        
        public int CreateLobby(int playerId, string lobbyName)
        {
            // create a new lobby object

            Lobby l = new Lobby();
            l.name = lobbyName;
            l.id = getNextLobbyId();
            l.players = new List<Player>();
            lobbies[l.id] = l; // put the lobby in the lobbies dict
            // put the player who created the lobby into the lobby
            JoinLobby(playerId, l.id);
            

            return l.id;
        }

        public string GetAllLobbies()
        {
            string s = "";

            if (lobbies.Count > 0)
            {
                foreach (Lobby l in lobbies.Values)
                {
                    s += "Lobby " + l.id + ":\n\tName: " + l.name + "\n\tPlayers:";
                    if (l.players.Count > 0)
                    {
                        foreach (Player p in l.players)
                        {
                            s += "\n\t\t" + p.name + " ID: " + p.id;
                        }
                    }
                    else
                    {
                        s += "\n\t\tNo Players";
                    }

                    s += "\n\n";

                }
            }
            else
            {
                s += "No Lobbies";
            }



            return s;
        }


        public string GetPlayerStatus(int playerId)
        {
            string status = "";
            if (players.TryGetValue(playerId, out Player p))
            {
                // inside here, the player exists
                if (p.activeLobby == -1)
                {
                    status = "Player " + p.name + " is not in a lobby.";
                }
                else
                {
                    if (lobbies.TryGetValue(p.activeLobby, out Lobby l))
                    {
                        // active lobby exists
                        status = "Player " + p.name + " is in lobby " + l.name + " with ID: " + l.id;
                    }
                    else
                    {
                        status = "Player " + p.name + " has stale lobby id.";
                    }


                }
            }
            else
            {
                status = "Player does not exist";
            }

            return status;
        }

        public bool JoinLobby(int playerId, int lobbyId)
        {
            if (players.TryGetValue(playerId, out Player p))
            {
                // inside here, the player exists

                if (lobbyId == p.activeLobby)
                {
                    // player has already joined this lobby
                    return true;
                }

                
                if (lobbies.TryGetValue(lobbyId, out Lobby l))
                {
                    // lobby exists
                    if (l.players.Count < maxPlayersInLobby)
                    {
                        // lobby is not yet at max player count. go ahead and add the player
                        l.players.Add(p);

                        // remove the player from their active lobby if it exists
                        LeaveLobby(p.id, p.activeLobby);

                        p.activeLobby = l.id;
                        return true;
                    }

                }
            }

            // either the player doesn't exist or the lobby doesn't exist


            return false;
        }

        public bool LeaveLobby(int playerId, int lobbyId)
        {
            if (players.TryGetValue(playerId, out Player p))
            {
                // inside here, the player exists
                if (lobbies.TryGetValue(lobbyId, out Lobby l))
                {
                    // lobby exists
                    int relevantPlayerIndex = l.players.FindIndex(match => match.id == p.id);
                    if (relevantPlayerIndex != -1)
                    {
                        // player was found in lobby
                        l.players.RemoveAt(relevantPlayerIndex);
                        p.activeLobby = -1;

                        if (l.players.Count == 0)
                        {
                            // lobby is now empty, delete
                            lobbies.Remove(l.id);
                        }

                        return true;
                    }

                }
            }

            return false;
        }


        
        public int RegisterPlayer(string name)
        {
            // create a new player object
            Player p = new Player();
            p.name = name;
            p.id = getNextPlayerId();
            p.activeLobby = -1; // player is not in a lobby

            players[p.id] = p; // put the player in the list of active players
            return p.id;
        }

        public List<Lobby> GetAllLobbies_v2()
        {
            return lobbies.Values.ToList();
        }

        public List<Player> GetAllPlayers()
        {
            return players.Values.ToList();
        }

        public Lobby FindFirstLobbyWithSpace()
        {
            

            // look for an existing lobby that has space
            foreach (Lobby l in lobbies.Values)
            {
                if (!l.isValid)
                {
                    continue;
                }

                if (l.players.Count() < maxPlayersInLobby)
                {
                    // Lobby has space
                    return l;
                }
            }

            return null;
        }

        public Lobby QuickJoin(int playerId)
        {
            if (!players.TryGetValue(playerId, out Player p))
            {
                // player doesn't exist
                Lobby i = new Lobby();
                i.isValid = false;
                return i;
            }
            Lobby l = FindFirstLobbyWithSpace();
            if (l != null)
            {
                JoinLobby(playerId, l.id);
            }
            else
            {
                // There are no existing lobbies with available space
                // make a new lobby for the player
                // CreateLobby automatically puts the player in the newly created lobby
                {
                    l = lobbies[CreateLobby(playerId, "New Quick-Join Lobby")];
                }
            }

            return l;
        }

        public Player GetPlayer(int playerId)
        {
            if (players.TryGetValue(playerId,out Player p))
            {
                return p;
            }

            return null;
        }

        public Lobby GetLobby(int lobbyId)
        {
            if (lobbies.TryGetValue(lobbyId, out Lobby l))
            {
                return l;
            }

            return null;
        }

        public int GetNumPlayers()
        {
            return players.Count();
        }

        public int GetNumLobbies()
        {
            return lobbies.Count();
        }

        public void DeleteAll()
        {
            players.Clear();
            lobbies.Clear();
            nextPlayerId = 0;
            nextLobbyId = 0;
        }

    }
}
