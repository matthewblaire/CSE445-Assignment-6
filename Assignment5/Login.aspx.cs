using Assignment6;
using Hasher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Redirect to home screen if already logged in 
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }

        }

        //  Login to a staff or member account using the entered information
        // By Matthew Blaire
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username.Length == 0 || password.Length == 0)
            {
                lblError.Text = "Please enter a username and a password.";
                return;
            }

            // first check if this is a staff account 
            string storedHash = XMLStaffRepository.GetPasswordHashForUsername(username);

            bool validLogin = false;
            PlayerProfile profile = null;
            if (storedHash != null)
            {
                // this is a staff account
                validLogin = PasswordHasher.VerifyHash(password, storedHash);
            }
            else
            {
                // check if this is a valid player account
                var playerService = new PlayerProfileService();

                profile = playerService.GetPlayerProfileByUsername(username);

                if (profile != null) 
                { 
                    // this is a player account
                    // service expects a hash
                    string pwHash = PasswordHasher.GetHash(password);
                    validLogin = playerService.VerifyPassByUsername(username, pwHash);

                }
            }

            if (!validLogin)
            {
                lblError.Text = "Invalid username or password.";
                return;
            }

            // Set session state player ID
            if (profile != null)
                Session["PlayerId"] = profile.PlayerId;

            // Redirect the user back to whichever page bounced them here
            
            FormsAuthentication.RedirectFromLoginPage(username, false);
          
        }

        
    }
}