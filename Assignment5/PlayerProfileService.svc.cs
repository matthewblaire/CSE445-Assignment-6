using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace Assignment6
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "PlayerProfileService" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select PlayerProfileService.svc or PlayerProfileService.svc.cs at the Solution Explorer and start debugging.
    /// <summary>
    /// Player repository interface
    /// Will assist in replacement of JSON storage with database
    /// </summary>
    public interface IPlayerRepository
    {
        bool Add(Player player);
        Player GetById(Guid playerId);
        Player GetByUsername(string username);
        IEnumerable<Player> GetAllPlayers();
        bool DeleteById(Guid playerId);
        bool DeleteByUsername(string username);
        bool UpdatePassword(Guid playerId, string passwordHash);
        Player Update(Player player);
        bool EmailExists(string email);
        bool UsernameExists(string username);
    }
    public class XMLPlayerRepository : IPlayerRepository
    {
        private readonly string filePath;
        private Dictionary<Guid, Player> playerList = new Dictionary<Guid, Player>();

        public XMLPlayerRepository(string filePath = "Member.xml")
        {
            this.filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", filePath);
            if (!File.Exists(this.filePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(this.filePath));
                new XDocument(new XElement("Members")).Save(this.filePath);
            }
            else
                Load();
        }

        /// <summary>
        /// Add player to repository
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public bool Add(Player player)
        {
            playerList[player.PlayerId] = player;
            Save();
            return true;
        }

        /// <summary>
        /// Get player from repository
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public Player GetById(Guid playerId)
        {
            if (playerList.ContainsKey(playerId))
                return playerList[playerId];
            return null;
        }


        /// <summary>
        /// Gets player by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public Player GetByUsername(string username)
        {
            if (!UsernameExists(username))
                return null;

            Guid id = GetIdByUsername(username);
            if (id != Guid.Empty)
                return playerList[id];
            return null;
        }

        /// <summary>
        /// Get all players from repo
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Player> GetAllPlayers()
        {
            return playerList.Values;
        }

        /// <summary>
        /// Delete player from repo
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public bool DeleteById(Guid playerId)
        {
            if (playerList.Remove(playerId))
            {
                Save();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Update player list 
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public Player Update(Player player)
        {
            playerList[player.PlayerId] = player;
            Save();
            return playerList[player.PlayerId];
        }

        /// <summary>
        /// Helper function to determine if email already exists
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public bool EmailExists(string email)
        {
            foreach (var kvp in playerList)
            {
                if (kvp.Value.Email == email)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Helper function to determine if username already exists
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool UsernameExists(string username)
        {
            foreach (var kvp in playerList)
            {
                if (kvp.Value.Username == username)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Helper function to retrieve id by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public Guid GetIdByUsername(string username)
        {
            foreach (var kvp in playerList)
            {
                if (kvp.Value.Username == username)
                    return kvp.Value.PlayerId;
            }
            return Guid.Empty;
        }

        /// <summary>
        /// Function to save repository to XML file
        /// </summary>
        private void Save()
        {
            // Create temporary file path
            string tempPath = filePath + ".tmp";

            // Create new XDocument with Members root
            XDocument doc = new XDocument();
            XElement root = new XElement("Members");
            doc.Add(root);

            // For all players in list, add a member element to root (Members)
            foreach (var kvp in playerList)
            {
                Player player = kvp.Value;
                root.Add(new XElement("Member",
                    new XElement("PlayerId", player.PlayerId.ToString()),
                    new XElement("FirstName", player.FirstName),
                    new XElement("LastName", player.LastName),
                    new XElement("Username", player.Username),
                    new XElement("PasswordHash", player.PasswordHash),
                    new XElement("Email", player.Email),
                    new XElement("AvatarUrl", player.AvatarUrl),
                    new XElement("FavoriteGames", player.FavoriteGames == null? "" : string.Join(",", player.FavoriteGames)),
                    new XElement("RegisterDate", player.RegisterDate.ToString("yyyy-MM-dd HH:mm:ss")),
                    new XElement("Bio", player.Bio),
                    new XElement("Role", player.Role),
                    new XElement("Status", player.Status)
                ));
            }
            doc.Save(tempPath);

            if (File.Exists(filePath))
                File.Replace(tempPath, filePath, null);
        }

        /// <summary>
        /// Function to load repository from XML file
        /// </summary>
        /// <returns></returns>
        private bool Load()
        {
            // If file doesnt exist, error
            if (!File.Exists(filePath)) return false;

            // Load document
            XDocument doc = XDocument.Load(filePath);

            // If xml document doesnt contain root, error
            if (doc.Root == null) return false;

            // For each member, add to memberList
            foreach (var member in doc.Root.Elements("Member"))
            {
                // Create player
                Player player = new Player();

                // Handle potential null values
                string playerId = (string)member.Element("PlayerId");
                string registerDate = (string)member.Element("RegisterDate");
                string favoriteGames = (string)member.Element("FavoriteGames");
                if (playerId == null) continue;
                if (registerDate == null) registerDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Assign player values
                player.PlayerId = Guid.Parse(playerId);
                player.RegisterDate = DateTime.Parse(registerDate);
                player.FirstName = (string)member.Element("FirstName");
                player.LastName = (string)member.Element("LastName");
                player.Username = (string)member.Element("Username");
                player.FavoriteGames = (favoriteGames == null ? new string[0] : favoriteGames.Split(','));
                player.AvatarUrl = (string)member.Element("AvatarUrl");
                player.Email = (string)member.Element("Email");
                player.Bio = (string)member.Element("Bio");
                player.PasswordHash = (string)member.Element("PasswordHash");
                player.Role = (string)member.Element("Role") ?? "Member";
                player.Status = (string)member.Element("Status") ?? "Active";
                playerList[player.PlayerId] = player;
            }
            return true;
        }

        /// <summary>
        /// Delets player by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool DeleteByUsername(string username)
        {
            Guid id = GetIdByUsername(username);
            if (playerList.Remove(id))
            {
                Save();
                return true;
            }
            return false;
        }

        public bool UpdatePassword(Guid playerId, string passwordHash)
        {
            if (playerList[playerId] != null)
            {
                playerList[playerId].PasswordHash = passwordHash;
                Save();
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// Player profile service class
    /// Used for creating, reading, updating, and deleting player profiles
    /// </summary>
    public class PlayerProfileService : IPlayerProfileService
    {
        private IPlayerRepository playerRepo = new XMLPlayerRepository();

        /// <summary>
        /// Creates a player profile with the given request.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CreatePlayerProfileResponse CreatePlayer(CreatePlayerRequest request)
        {
            // Create Player from request
            Player player = new Player();
            player.FirstName = request.FirstName;
            player.LastName = request.LastName;
            player.Username = request.Username;
            player.FavoriteGames = request.FavoriteGames;
            player.AvatarUrl = request.AvatarUrl;
            player.RegisterDate = DateTime.Now;
            player.PlayerId = Guid.NewGuid();
            player.Email = request.Email;
            player.Bio = request.Bio;
            player.PasswordHash = request.Password; // Sender should hash the password.
            player.Role = "Member";
            player.Status = "Active";

            // Create Reponse
            CreatePlayerProfileResponse response = new CreatePlayerProfileResponse();
            response.Message = new List<string>();
            response.Success = true;

            // Check null/whitespace username
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                response.Success = false;
                response.Message.Add("Missing username");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                response.Success = false;
                response.Message.Add("Missing password");
            }

            // Check for valid email and matches standard email pattern
            if (!IsValidEmail(request.Email))
            {
                response.Success = false;
                response.Message.Add("Invalid email");
            }

            // Check for existing email
            if (playerRepo.EmailExists(request.Email))
            {
                response.Success = false;
                response.Message.Add("Email already exists");
            }

            // Check for existing username
            if (playerRepo.UsernameExists(request.Username))
            {
                response.Success = false;
                response.Message.Add("Username already exists");
            }

            // If all information is valid, we are successful, add player

            if (response.Success)
            {
                playerRepo.Add(player);
                response.PlayerProfile = new PlayerProfile(player);
            }
            return response;
        }

        /// <summary>
        /// Gets a player profile using the given player id
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public PlayerProfile GetPlayerProfile(string playerId)
        {
            Player player = playerRepo.GetById(Guid.Parse(playerId));
            return player != null ? new PlayerProfile(player) : null;
        }

        /// <summary>
        /// Updates a player profile using the given request
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PlayerProfile UpdatePlayerProfile(UpdatePlayerProfileRequest request)
        {
            Player player = playerRepo.GetById(request.PlayerId);
            if (player == null) return null;

            if (request.FavoriteGames != null)
                player.FavoriteGames = request.FavoriteGames;

            if (request.AvatarUrl != null)
                player.AvatarUrl = request.AvatarUrl;

            if (request.Bio != null)
                player.Bio = request.Bio;

            if (request.FirstName != null)
                player.FirstName = request.FirstName;

            if (request.LastName != null)
                player.LastName = request.LastName;

            if (request.Role != null)
                player.Role = request.Role;

            if (request.Status != null)
                player.Status = request.Status;

            playerRepo.Update(player);
            return new PlayerProfile(player);
        }

        /// <summary>
        /// Deletes a player profile using the given player Id.
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public bool DeletePlayerById(string playerId)
        {
            return playerRepo.DeleteById(Guid.Parse(playerId));
        }

        /// <summary>
        /// Helper function to check if email is valid
        /// Uses regex pattern checking to validate email
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        private static bool IsValidEmail(string email)
        {
            // Email pattern
            string pattern = "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$";
            if (string.IsNullOrWhiteSpace(email)) return false;
            if (!Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase))
                return false;
            return true;
        }

        /// <summary>
        /// Function to get all player profiles from the repository
        /// </summary>
        /// <returns></returns>
        public List<PlayerProfile> GetAllPlayerProfiles()
        {
            IEnumerable<Player> players = playerRepo.GetAllPlayers();
            List<PlayerProfile> profiles = new List<PlayerProfile>();

            foreach (Player player in players)
            {
                PlayerProfile profile = new PlayerProfile(player);
                profiles.Add(profile);
            }
            return profiles;
        }

        /// <summary>
        /// Verifies password by id
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="passwordHash"></param>
        /// <returns></returns>
        public bool VerifyPassById(string playerId, string passwordHash)
        {
            if (string.IsNullOrEmpty(playerId) || string.IsNullOrEmpty(passwordHash))
                return false;

            Player player = playerRepo.GetById(Guid.Parse(playerId));
            if (player == null) return false;

            return (player.PasswordHash == passwordHash);
        }

        /// <summary>
        /// Verifies password in repository by username
        /// </summary>
        /// <param name="username"></param>
        /// <param name="passwordHash"></param>
        /// <returns></returns>
        public bool VerifyPassByUsername(string username, string passwordHash)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(passwordHash))
                return false;
            Player player = playerRepo.GetByUsername(username);
            if (player == null) return false;

            return (player.PasswordHash == passwordHash);
        }

        /// <summary>
        /// Deletes player from repository by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool DeletePlayerByUsername(string username)
        {
            return playerRepo.DeleteByUsername(username);
        }

        /// <summary>
        /// Function to get player profile from repository by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public PlayerProfile GetPlayerProfileByUsername(string username)
        {
            Player player = playerRepo.GetByUsername(username);
            return player == null ? null : new PlayerProfile(player);
        }

        public bool UpdatePasswordById(string playerId, string oldPasswordHash, string newPasswordHash)
        {
            if (VerifyPassById(playerId, oldPasswordHash))
            {
                playerRepo.UpdatePassword(Guid.Parse(playerId), newPasswordHash);
                return true;
            }
            return false;
        }
    }
}
