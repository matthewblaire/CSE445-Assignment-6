using Assignment6;
using Assignment5.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Xml;
using Assignment5.AchievementServiceReference;

namespace Assignment5
{
    public partial class Member : System.Web.UI.Page
    {

        // Make sure staff users are bounced. This could be replaced by a redirect.
        // By Matthew Blaire
        bool EnsureNotStaff()
        {
            if (XMLStaffRepository.UsernameIsStaff(User.Identity.Name))
            {
                Response.StatusCode = 403;
                Response.StatusDescription = "Staff cannot use member page. Please log in to or create member account.";
                Response.End();
                return false;
            }
            return true;
        }

        // By Nick and Matthew
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!EnsureNotStaff())
            {
                return;
            }

            // Set multi view to lobbies view on first load
            if (!IsPostBack)
            {
                MultiView_Content.SetActiveView(View_Lobbies);
            }

            // TODO: use this profile for the edit profile view
            PlayerProfileService playerService = new PlayerProfileService();
            PlayerProfile userProfile = playerService.GetPlayerProfileByUsername(User.Identity.Name);
            
            // Make sure profile actually exists
            if (userProfile == null)
            {
                Response.StatusCode = 403;
                Response.StatusDescription = "Please log in.";
                Response.End();
                return;
            }

            ProfileImage.ImageUrl = "~/Images/blank-profile-400x400.png";
            Label_Profile_JoinDate.Text = "1/1/26";
            Label_Profile_Username.Text = userProfile.Username;

            
        }

        //helper method for retrieving the achievements for the current player.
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

        protected void Button_EditProfile_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_EditProfile);
        }

        protected void Button_Lobbies_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_Lobbies);
        }

        protected void Button_Achievements_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_Achievements);

            PlayerProfileService playerService = new PlayerProfileService();
            PlayerProfile userProfile =
                playerService.GetPlayerProfileByUsername(User.Identity.Name);

            if (userProfile == null)
            {
                Label_Achievements.Text = "Unable to find your player profile.";
                return;
            }

            try
            {
                using (var client = CreateAchievementClient())
                {
                    // retrieve all available achievements.
                    string allAchievementsXml = client.GetAllAchievements();

                    // retrieve achievements earned by this player.
                    string earnedAchievementsXml =
                        client.GetPlayerAchievements(userProfile.PlayerId.ToString());
                    
                    string html = "";

                    XmlDocument allAchievementsDoc = new XmlDocument();
                    allAchievementsDoc.LoadXml(allAchievementsXml);

                    XmlDocument earnedAchievementsDoc = new XmlDocument();
                    earnedAchievementsDoc.LoadXml(earnedAchievementsXml);

                    foreach (XmlNode achievement in
                        allAchievementsDoc.SelectNodes("/Achievements/Achievement"))
                    {
                        string id = achievement["Id"].InnerText;
                        string name = achievement["Name"].InnerText;
                        string description = achievement["Description"].InnerText;
                        string points = achievement["Points"].InnerText;

                        XmlNode earnedRecord = earnedAchievementsDoc.SelectSingleNode(
                            "/PlayerAchievements/PlayerAchievement[Achievement/Id='" +
                            id + "']"
                        );

                        bool earned = earnedRecord != null;

                        html += "<div class='achievement-card'>";
                        html += "<h3>" + Server.HtmlEncode(name);

                        if (earned)
                        {
                            html += " - Earned";
                        }
                        else
                        {
                            html += " - Locked";
                        }

                        html += "</h3>";
                        html += "<p>" + Server.HtmlEncode(description) + "</p>";
                        html += "<p>" + Server.HtmlEncode(points) + " points</p>";

                        if (earned)
                        {
                            string dateEarned = earnedRecord["DateEarned"].InnerText;

                            html += "<p>Earned: " +
                                Server.HtmlEncode(dateEarned) + "</p>";
                        }

                        html += "</div>";
                    }

                    Label_Achievements.Text = html;
                }
            }
            catch (Exception ex)
            {
                Label_Achievements.Text =
                    "Unable to load achievements: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        protected void Button_Settings_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_Settings);
        }

        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            FormsAuthentication.RedirectToLoginPage();
        }
    }
}