using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace GameSessionService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IGameSessionService
    {
        /// <summary>
        /// registers a player and gives them an id
        /// </summary>
        /// <param name="name">string containing the player's name</param>
        /// <returns>int containing the player's id</returns>
        [OperationContract]
        int RegisterPlayer(string name);

        /// <summary>
        /// creates a lobby and moves the player into it if they exist. otherwise creates an empty lobby
        /// </summary>
        /// <param name="playerId">int containing the player id</param>
        /// <param name="lobbyName">string containing the lobby name</param>
        /// <returns>int containing the new lobby id</returns>
        [OperationContract]
        int CreateLobby(int playerId, string lobbyName);


        /// <summary>
        /// moves the player from their old lobby into this lobby if there is room. lobbies hold up to 4 players
        /// </summary>
        /// <param name="playerId">int containing the player id</param>
        /// <param name="lobbyId">int containing the lobby id</param>
        /// <returns>bool that is true if the player joined, false if either id does not exist or the lobby is full</returns>
        [OperationContract]
        bool JoinLobby(int playerId, int lobbyId);

        /// <summary>
        /// removes the player from the lobby and clears their active lobby
        /// </summary>
        /// <param name="playerId">int containing the player id</param>
        /// <param name="lobbyId">int containing the lobby id</param>
        /// <returns>bool that is true if the player left, false if either id does not exist or the player is not in that lobby</returns>
        [OperationContract]
        bool LeaveLobby(int playerId, int lobbyId);

        /// <summary>
        /// gets all the lobbies and the players in each one
        /// </summary>
        /// <returns>string containing lobby names, ids, and players, or No Lobbies if there are none</returns>
        [OperationContract]
        string GetAllLobbies();

        /// <summary>
        /// checks which lobby the player is in
        /// </summary>
        /// <param name="playerId">int containing the player id</param>
        /// <returns>string describing the player's lobby status, or saying the player does not exist or has a stale lobby id</returns>
        [OperationContract]
        string GetPlayerStatus(int playerId);

        [OperationContract]
        Player GetPlayer(int playerId);

        [OperationContract]
        Lobby GetLobby(int lobbyId);

        [OperationContract]
        int GetNumPlayers();

        [OperationContract]
        int GetNumLobbies();

        [OperationContract] 
        List<Lobby> GetAllLobbies_v2();

        [OperationContract]
        List<Player> GetAllPlayers();




        [OperationContract]
        Lobby QuickJoin(int playerId);

        [OperationContract]
        void DeleteAll();

    }

    /// <summary>
    /// stores a player's name, id, and active lobby. -1 means they are not in a lobby
    /// </summary>
    [DataContract]
    public class Player
    {
        [DataMember]
        public int id;
        [DataMember]
        public string name;
        [DataMember]
        public int activeLobby;
    }


    /// <summary>
    /// stores a lobby's name, id, and list of players
    /// </summary>
    [DataContract]
    public class Lobby
    {
        [DataMember]
        public bool isValid = true;
        [DataMember]
        public string name;
        [DataMember]
        public int id;
        [DataMember]
        public List<Player> players;
        
        
        
    }

    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    [DataContract]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Hello ";

        [DataMember]
        public bool BoolValue
        {
            get { return boolValue; }
            set { boolValue = value; }
        }

        [DataMember]
        public string StringValue
        {
            get { return stringValue; }
            set { stringValue = value; }
        }
    }
}
