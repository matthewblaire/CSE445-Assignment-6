using Assignment6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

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

        protected void Button_EditProfile_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_EditProfile);
        }

        protected void Button_Lobbies_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_Lobbies);
        }

        protected void Button_Settings_Click(object sender, EventArgs e)
        {
            MultiView_Content.SetActiveView(View_Settings);
        }
    }
}