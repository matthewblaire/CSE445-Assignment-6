using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Xml;

namespace Assignment5.Services
{

    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]

    public class AchievementService : WebService
    {
        //Returns all achievements from Achievements.xml.
        [WebMethod(Description = "Retrives all available achievements.")]
        public string GetAllAchievements()
        {
            //Locate the .xml file that stores the achievements inside the applications Data folder.
            string filePath = Server.MapPath("~/App_Data/Achievements.xml");

            //Load the achievements.
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filePath);

            //Return the document as a string.
            return xmlDoc.DocumentElement.OuterXml;
        }

        [WebMethod(Description = "Retrieves all achievements earned by a specific player")]
        public string GetPlayerAchievements(string playerId)
        {
            Guid parsedPlayerId;

            //Reject invalid IDs
            if (!Guid.TryParse(playerId, out parsedPlayerId))
            {
                return "<PlayerAchievements/>";

            }

            playerId = parsedPlayerId.ToString();

            //Locate both achievement.xml and playerachievements.xml.
            string playerFile = Server.MapPath("~/App_Data/PlayerAchievements.xml");
            string achievementFile = Server.MapPath("~/App_Data/Achievements.xml");

            //Load the documents.
            XmlDocument playerDoc = new XmlDocument();
            playerDoc.Load(playerFile);

            XmlDocument achievementDoc = new XmlDocument();
            achievementDoc.Load(achievementFile);

            //Create the new document to be returned.
            XmlDocument resultDoc = new XmlDocument();

            XmlElement root = resultDoc.CreateElement("PlayerAchievements");
            resultDoc.AppendChild(root);

            //Find the record of the requested player.
            XmlNodeList records = playerDoc.SelectNodes(
                "/PlayerAchievements/PlayerAchievement[PlayerId='" +
                playerId + "']");

            foreach (XmlNode record in records)
            {
                //Retrieve the achievement ID.
                string achievementId = record["AchievementId"].InnerText;

                //Find the corresponding definition.
                XmlNode achievement = achievementDoc.SelectSingleNode(
                     "/Achievements/Achievement[Id='" +
                    achievementId + "']");

                //Create a record of that achievement.
                if (achievement != null)
                {
                    XmlElement playerAchievement =
                           resultDoc.CreateElement("PlayerAchievement");

                    XmlElement idElement =
                        resultDoc.CreateElement("PlayerId");

                    idElement.InnerText = playerId.ToString();

                    XmlElement dateElement =
                        resultDoc.CreateElement("DateEarned");

                    dateElement.InnerText =
                        record["DateEarned"]?.InnerText ?? "";

                    // Add the full achievement information.
                    XmlNode importedAchievement =
                        resultDoc.ImportNode(achievement, true);

                    playerAchievement.AppendChild(idElement);
                    playerAchievement.AppendChild(dateElement);
                    playerAchievement.AppendChild(importedAchievement);

                    root.AppendChild(playerAchievement);
                }
            }

            return resultDoc.DocumentElement.OuterXml;
        }

        [WebMethod(Description = "Awards an achievement to a player.")]
        public string AwardAchievement(string playerId,int achievementId)
        {
            Guid parsedPlayerId;

            //Reject invalid IDs
            if (!Guid.TryParse(playerId, out parsedPlayerId) || achievementId <= 0)
            {
                return "<PlayerAchievements/>";

            }

            playerId = parsedPlayerId.ToString();

            //Locate both achievement.xml and playerachievements.xml.
            string playerFile = Server.MapPath("~/App_Data/PlayerAchievements.xml");
            string achievementFile = Server.MapPath("~/App_Data/Achievements.xml");

            //Load the achievement definitions.
            XmlDocument achievementDoc = new XmlDocument();
            achievementDoc.Load(achievementFile);

            //Verify that the achievement exists.
            XmlNode achievement = achievementDoc.SelectSingleNode(
                "/Achievements/Achievement[Id='" + achievementId + "']");

            if(achievement == null)
            {
                return "The achievement does not exist";
            }

            //Load the selected player document.
            XmlDocument playerDoc = new XmlDocument();
            playerDoc.Load(playerFile);

            //Check if the player already has the achievement.
            XmlNode checkExisting = playerDoc.SelectSingleNode(
                "/PlayerAchievements/PlayerAchievement[PlayerId='" +
                playerId + "' and AchievementId='" + achievementId + "']");

            if (checkExisting != null)
            {
                return "This player has already earned this achievement.";
            }

            //Create a new player achievement record.
            XmlElement playerAchievement =
                playerDoc.CreateElement("PlayerAchievement");

            XmlElement playerIdElement =
                playerDoc.CreateElement("PlayerId");

            playerIdElement.InnerText = playerId.ToString();

            XmlElement achievementIdElement =
                playerDoc.CreateElement("AchievementId");

            achievementIdElement.InnerText = achievementId.ToString();

            XmlElement dateEarnedElement =
                playerDoc.CreateElement("DateEarned");

            dateEarnedElement.InnerText =
                XmlConvert.ToString(DateTime.UtcNow, XmlDateTimeSerializationMode.Utc);

            //Add the elements to the record.
            playerAchievement.AppendChild(playerIdElement);
            playerAchievement.AppendChild(achievementIdElement);
            playerAchievement.AppendChild(dateEarnedElement);

            //Add the record to the PlayerAchievement.xml doc.
            playerDoc.DocumentElement.AppendChild(playerAchievement);

            //Save the results.
            playerDoc.Save(playerFile);

            return "Achievement sucessfully awarded to player " + playerId + ".";
        }

        
        [WebMethod(Description = "Adds a new achievement.")]
        public string AddAchievement(string name, string description, int points)
        {
            // Validate the supplied information.
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Achievement name cannot be empty.";
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                return "Achievement description cannot be empty.";
            }

            if (points <= 0)
            {
                return "Achievement points must be greater than zero.";
            }

            string filePath = Server.MapPath("~/App_Data/Achievements.xml");

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filePath);

            // Prevent duplicates.
            foreach (XmlNode achievement in
                xmlDoc.SelectNodes("/Achievements/Achievement"))
            {
                if (string.Equals(
                    achievement["Name"].InnerText.Trim(),
                    name.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return "An achievement with this name already exists.";
                }
            }

            // Find the next available achievment Id.
            int nextId = 1;

            foreach (XmlNode achievement in
                xmlDoc.SelectNodes("/Achievements/Achievement"))
            {
                int existingId;

                if (int.TryParse(achievement["Id"].InnerText, out existingId))
                {
                    if (existingId >= nextId)
                    {
                        nextId = existingId + 1;
                    }
                }
            }

            // Create the new achievement.
            XmlElement newAchievement = xmlDoc.CreateElement("Achievement");

            XmlElement idElement = xmlDoc.CreateElement("Id");
            idElement.InnerText = nextId.ToString();

            XmlElement nameElement = xmlDoc.CreateElement("Name");
            nameElement.InnerText = name.Trim();

            XmlElement descriptionElement = xmlDoc.CreateElement("Description");
            descriptionElement.InnerText = description.Trim();

            XmlElement pointsElement = xmlDoc.CreateElement("Points");
            pointsElement.InnerText = points.ToString();

            newAchievement.AppendChild(idElement);
            newAchievement.AppendChild(nameElement);
            newAchievement.AppendChild(descriptionElement);
            newAchievement.AppendChild(pointsElement);

            xmlDoc.DocumentElement.AppendChild(newAchievement);

            // Save the updated XML document.
            xmlDoc.Save(filePath);

            return "Achievement successfully added with ID " + nextId + ".";
        }

        [WebMethod(Description = "Deletes an achievement if it has not been awarded.")]
        public string DeleteAchievement(int achievementId)
        {
            // Validate the achievement ID.
            if (achievementId <= 0)
            {
                return "Invalid achievement ID.";
            }

            // Locate both XML files.
            string achievementFile =
                Server.MapPath("~/App_Data/Achievements.xml");

            string playerFile =
                Server.MapPath("~/App_Data/PlayerAchievements.xml");

            // Load the player achievement records.
            XmlDocument playerDoc = new XmlDocument();
            playerDoc.Load(playerFile);

            // Check whether any player has earned this achievement.
            XmlNode existingAward = playerDoc.SelectSingleNode(
                "/PlayerAchievements/PlayerAchievement[AchievementId='" +
                achievementId + "']");

            if (existingAward != null)
            {
                return "This achievement cannot be deleted because players have already earned it.";
            }

            // Load the achievement definitions.
            XmlDocument achievementDoc = new XmlDocument();
            achievementDoc.Load(achievementFile);

            // Find the achievement.
            XmlNode achievement = achievementDoc.SelectSingleNode(
                "/Achievements/Achievement[Id='" +
                achievementId + "']");

            if (achievement == null)
            {
                return "Achievement not found.";
            }

            // Remove the achievement.
            achievement.ParentNode.RemoveChild(achievement);

            // Save the updated XML document.
            achievementDoc.Save(achievementFile);

            return "Achievement successfully deleted.";
        }
    }
}
