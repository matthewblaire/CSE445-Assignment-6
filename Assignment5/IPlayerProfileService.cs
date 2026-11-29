using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Assignment6
{

    [ServiceContract]
    public interface IPlayerProfileService
    {
        [OperationContract]
        CreatePlayerProfileResponse CreatePlayer(CreatePlayerRequest request);

        [OperationContract]
        PlayerProfile GetPlayerProfile(string playerId);

        [OperationContract]
        PlayerProfile GetPlayerProfileByUsername(string username);

        [OperationContract]
        PlayerProfile UpdatePlayerProfile(UpdatePlayerProfileRequest request);

        [OperationContract]
        bool DeletePlayerById(string playerId);

        [OperationContract]
        bool DeletePlayerByUsername(string username);

        [OperationContract]
        bool VerifyPassById(string playerId, string passwordHash);

        [OperationContract]
        bool VerifyPassByUsername(string username, string passwordHash);

        [OperationContract]
        bool UpdatePasswordById(string playerId, string oldPasswordHash, string newPasswordHash);

        [OperationContract]
        List<PlayerProfile> GetAllPlayerProfiles();
    }


    // Use a data contract as illustrated in the sample below to add composite types to service operations.

    [DataContract]
    public class CreatePlayerRequest
    {
        [DataMember] public string FirstName { get; set; }
        [DataMember] public string LastName { get; set; }
        [DataMember] public string Username { get; set; }
        [DataMember] public string Password { get; set; }
        [DataMember] public string Email { get; set; }
        [DataMember] public string AvatarUrl { get; set; }
        [DataMember] public string[] FavoriteGames { get; set; }
        [DataMember] public string Bio { get; set; }

    }

    [DataContract]
    public class UpdatePlayerProfileRequest
    {
        [DataMember] public Guid PlayerId { get; set; }
        [DataMember] public string AvatarUrl { get; set; }
        [DataMember] public string[] FavoriteGames { get; set; }
        [DataMember] public string FirstName { get; set; }
        [DataMember] public string LastName { get; set; }
        [DataMember] public string Bio { get; set; }
        [DataMember] public string Role { get; set; }
        [DataMember] public string Status { get; set; }
    }

    [DataContract]
    public class CreatePlayerProfileResponse
    {
        [DataMember] public bool Success { get; set; }
        [DataMember] public List<string> Message { get; set; }
        [DataMember] public PlayerProfile PlayerProfile { get; set; }
    }

    public class Player
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid PlayerId { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Username { get; set; }
        public DateTime RegisterDate { get; set; }
        public string AvatarUrl { get; set; }
        public string[] FavoriteGames { get; set; }
        public string Bio { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }

    [DataContract]
    public class PlayerProfile
    {
        [DataMember] public Guid PlayerId { get; set; }
        [DataMember] public string Username { get; set; }
        [DataMember] public string FirstName { get; set; }
        [DataMember] public string LastName { get; set; }
        [DataMember] public string Email { get; set; }
        [DataMember] public DateTime RegisterDate { get; set; }
        [DataMember] public string AvatarUrl { get; set; }
        [DataMember] public string[] FavoriteGames { get; set; }
        [DataMember] public string Bio { get; set; }
        [DataMember] public string Role { get; set; }
        [DataMember] public string Status { get; set; }

        private PlayerProfile() { }

        public PlayerProfile(Player player)
        {
            PlayerId = player.PlayerId;
            Username = player.Username;
            FirstName = player.FirstName;
            LastName = player.LastName;
            Email = player.Email;
            RegisterDate = player.RegisterDate;
            AvatarUrl = player.AvatarUrl;
            FavoriteGames = player.FavoriteGames;
            Bio = player.Bio;
            Role = player.Role;
            Status = player.Status;
        }
    }
}
