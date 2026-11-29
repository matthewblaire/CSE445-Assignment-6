using Assignment5.AchievementServiceReference;
using Assignment6;
using Hasher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Assignment5
{
    public partial class Staff : System.Web.UI.Page
    {
        // Matthew Blaire: Ensure user is authenticated and is staff
        void EnsureAuthenticatedStaff()
        {
            if (!User.Identity.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
                return;
            }

            string username = User.Identity.Name;
            if (XMLStaffRepository.UsernameIsStaff(username) == false)
            {
                // User is not staff
                Response.StatusCode = 403;
                Response.StatusDescription = "User is not staff.";

                // Uncomment this if we wanna just redirect unauthorized users to member page
                //Response.Redirect("~/Member.aspx"); 

                Response.End();
                return;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            EnsureAuthenticatedStaff();

            if (!IsPostBack)
            {
                MultiView_Staff.SetActiveView(View_Dashboard);
            }


        }


        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            FormsAuthentication.RedirectToLoginPage();
            Session.RemoveAll();
        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            MultiView_Staff.SetActiveView(View_Dashboard);
        }

        //shows all members registered to the website
        protected void btnUsers_Click(object sender, EventArgs e)
        {
            MultiView_Staff.SetActiveView(View_Users);

            try
            {
                PlayerProfileService playerService = new PlayerProfileService();

                List<PlayerProfile> players = playerService.GetAllPlayerProfiles();

                GridView_Users.DataSource = players;
                GridView_Users.DataBind();

                Label_Users.Text = "Registered players: " + players.Count;

                List<string> staffMembers = XMLStaffRepository.GetAllStaffUsernames();

                GridView_Staff.DataSource = staffMembers.Select(username => new
                {
                    Username = username
                }).ToList();

                GridView_Staff.DataBind();

                Label_Staff.Text = "Registered staff members: " + staffMembers.Count;
            }
            catch (Exception ex)
            {
                Label_Users.Text = "Unable to load users: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        //allows users to be deleted via a button in the displayed user grid
        protected void GridView_Users_RowCommand( object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeletePlayer")
            {
                return;
            }

            string playerId = e.CommandArgument.ToString();


            try
            {
                PlayerProfileService playerService =
                    new PlayerProfileService();

                bool deleted = playerService.DeletePlayerById(playerId);

                if (deleted)
                {
                    Label_Users.Text = "Player successfully deleted.";

                    btnUsers_Click(sender, e);
                }
                else
                {
                    Label_Users.Text = "Player could not be found.";
                }
            }
            catch (Exception ex)
            {
                Label_Users.Text = "Unable to delete player: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        //allows a new staff account to be created.
        protected void Button_CreateStaff_Click(object sender, EventArgs e)
        {
            string username = TextBox_StaffUsername.Text.Trim();
            string password = TextBox_StaffPassword.Text;
            string confirmPassword = TextBox_ConfirmStaffPassword.Text;


            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                Label_CreateStaff.Text = "Please fill in all fields.";
                return;
            }

            // Make sure the passwords match.
            if (password != confirmPassword)
            {
                Label_CreateStaff.Text = "The passwords do not match.";
                return;
            }

            // Check whether the username is already used by a staff member.
            if (XMLStaffRepository.UsernameIsStaff(username))
            {
                Label_CreateStaff.Text = "That username is already taken.";
                return;
            }

            try
            {
                // Hash the password before saving it.
                string passwordHash = PasswordHasher.GetHash(password);

                bool created = XMLStaffRepository.CreateStaffAccount(
                    username,
                    passwordHash
                );

                if (created)
                {
                    Label_CreateStaff.Text = "Staff account successfully created.";

                    // Clear the form.
                    TextBox_StaffUsername.Text = "";
                    TextBox_StaffPassword.Text = "";
                    TextBox_ConfirmStaffPassword.Text = "";

                    // Refresh the staff list.
                    btnUsers_Click(sender, e);
                }
                else
                {
                    Label_CreateStaff.Text = "Unable to create staff account.";
                }
            }
            catch (Exception ex)
            {
                Label_CreateStaff.Text =
              "Unable to create staff account: " +
               Server.HtmlEncode(ex.Message);
            }
        }

        //shows all achievements currently active on the service.

        protected void btnAchievements_Click(object sender, EventArgs e)
        {
            MultiView_Staff.SetActiveView(View_Achievements);

            try
            {
                using (var client = CreateAchievementClient())
                {
                    string achievementsXml = client.GetAllAchievements();

                    XmlDocument achievementsDoc = new XmlDocument();
                    achievementsDoc.LoadXml(achievementsXml);

                    List<Achievement> achievements = new List<Achievement>();

                    foreach (XmlNode node in
                        achievementsDoc.SelectNodes("/Achievements/Achievement"))
                    {
                        achievements.Add(new Achievement
                        {
                            Id = int.Parse(node["Id"].InnerText),
                            Name = node["Name"].InnerText,
                            Description = node["Description"].InnerText,
                            Points = int.Parse(node["Points"].InnerText)
                        });
                    }

                    GridView_Achievements.DataSource = achievements;
                    GridView_Achievements.DataBind();

                    PlayerProfileService playerService = new PlayerProfileService();

                    List<PlayerProfile> players =
                        playerService.GetAllPlayerProfiles();

                    DropDownList_Players.Items.Clear();

                    DropDownList_Players.Items.Add(
                        new ListItem("-- Select a Player --", "")
                    );

                    foreach (PlayerProfile player in players)
                    {
                        string displayName = player.Username + " (" +
                            player.FirstName + " " + player.LastName + ")";

                        DropDownList_Players.Items.Add(
                            new ListItem(displayName, player.PlayerId.ToString())
                        );
                    }

                    DropDownList_Achievements.Items.Clear();

                    DropDownList_Achievements.Items.Add(
                        new ListItem("-- Select an Achievement --", "")
                    );

                    foreach (Achievement achievement in achievements)
                    {
                        string displayName = achievement.Name + " (" +
                            achievement.Points + " points)";

                        DropDownList_Achievements.Items.Add(
                            new ListItem(displayName, achievement.Id.ToString())
                        );
                    }

                    Label_Achievements.Text =
                        "Available achievements: " + achievements.Count;
                }
            }
            catch (Exception ex)
            {
                Label_Achievements.Text =
                    "Unable to load achievements: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        //allows achievements to be deleted from the view achievements grid
        //but for ease of implementation this is only allowed if
        // an achievment has not be earned/assigned to any user.
        protected void GridView_Achievements_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteAchievement")
            {
                return;
            }

            int achievementId;

            if (!int.TryParse(e.CommandArgument.ToString(), out achievementId))
            {
                Label_Achievements.Text = "Invalid achievement ID.";
                return;
            }

            try
            {
                string result;

                using (var client = CreateAchievementClient())
                {
                    result = client.DeleteAchievement(achievementId);

                }

                btnAchievements_Click(sender, e);

                Label_Achievements.Text = Server.HtmlEncode(result);
            }
            catch (Exception ex)
            {
                Label_Achievements.Text =
                    "Unable to delete achievement: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        // allows a staff member to define and add a new achievement to the list.
        protected void Button_AddAchievement_Click(object sender, EventArgs e)
        {
            Label_AddAchievementResult.Text = "";

            string name = TextBox_AchievementName.Text.Trim();
            string description = TextBox_AchievementDescription.Text.Trim();

            int points;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(description))
            {
                Label_AddAchievementResult.Text =
                    "Please enter an achievement name and description.";
                return;
            }

            if (!int.TryParse(TextBox_AchievementPoints.Text, out points) ||
                points <= 0)
            {
                Label_AddAchievementResult.Text =
                    "Please enter a valid point value greater than zero.";
                return;
            }

            try
            {
                using (var client = CreateAchievementClient())
                {
                    string result = client.AddAchievement(name, description, points);

                    Label_AddAchievementResult.Text =
                        Server.HtmlEncode(result);


                    btnAchievements_Click(sender, e);


                    Label_AddAchievementResult.Text =
                        Server.HtmlEncode(result);

   
                    if (result.StartsWith(
                        "Achievement successfully added",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        TextBox_AchievementName.Text = "";
                        TextBox_AchievementDescription.Text = "";
                        TextBox_AchievementPoints.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                Label_AddAchievementResult.Text =
                    "Unable to add achievement: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        //allows a staff member to award an achievement to a member user.
        //(mostly for showcasing functionality, could be removed/modified if used with actual games).
        protected void Button_AwardAchievement_Click(object sender, EventArgs e)
        {
            Label_AwardAchievementResult.Text = "";

            // make sure a player was selected from the respective dropdown menu.
            string playerId = DropDownList_Players.SelectedValue;

            if (string.IsNullOrWhiteSpace(playerId))
            {
                Label_AwardAchievementResult.Text =
                    "Please select a player.";
                return;
            }

            // make sure an achievement was selected from the dropdown menu.
            int achievementId;

            if (!int.TryParse(
                DropDownList_Achievements.SelectedValue,
                out achievementId))
            {
                Label_AwardAchievementResult.Text =
                    "Please select an achievement.";
                return;
            }

            try
            {
                using (var client = CreateAchievementClient())
                {
                    string result = client.AwardAchievement(
                        playerId,
                        achievementId
                    );

                    Label_AwardAchievementResult.Text =
                        Server.HtmlEncode(result);
                }
            }
            catch (Exception ex)
            {
                Label_AwardAchievementResult.Text =
                    "Unable to award achievement: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        protected void btnLobbies_Click(object sender, EventArgs e)
        {
            MultiView_Staff.SetActiveView(View_Lobbies);
        }

        //Achievement service connection helper
        //By Rob
        private AchievementServiceSoapClient CreateAchievementClient()
        {
            string serviceUrl = ResolveUrl("~/AchievementService.asmx");

            string absoluteUrl = Request.Url.GetLeftPart(
                UriPartial.Authority
            ) + serviceUrl;

            var binding = new BasicHttpBinding();

            if (Request.IsSecureConnection)
            {
                binding.Security.Mode = BasicHttpSecurityMode.Transport;
            }
            else
            {
                binding.Security.Mode = BasicHttpSecurityMode.None;
            }

            binding.MaxReceivedMessageSize = 65536;

            var endpoint = new EndpointAddress(absoluteUrl);

            return new AchievementServiceSoapClient(binding, endpoint);
        }

        /*Helper method for setting sucess and error message styling. (Might not use)
         * 
         * 
        private void SetStatusMessage(
        Label label,
        string message,
        string status = "neutral")
        {
            label.Text = Server.HtmlEncode(message);

            switch (status)
            {
                case "success":
                    label.CssClass = "success-message";
                    break;

                case "error":
                    label.CssClass = "error-message";
                    break;

                default:
                    label.CssClass = "";
                    break;
            }
        }*/
    }
}