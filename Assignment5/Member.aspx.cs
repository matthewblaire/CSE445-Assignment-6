using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5
{
    public partial class Member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ProfileImage.ImageUrl = "~/Images/blank-profile-400x400.png";
            Label_Profile_JoinDate.Text = "1/1/26";
            Label_Profile_Username.Text = "Username";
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