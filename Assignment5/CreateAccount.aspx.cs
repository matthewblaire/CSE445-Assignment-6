using Assignment6;
using Hasher;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5
{
    public partial class CreateAccount : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Redirect to home screen if already logged in
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }

            
        }
  
        // Create a player account on the player profile service with the entered information
        // By Matthew Blaire
        protected void btnCreate_Click(object sender, EventArgs e)
        {
            // Create a player account
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();
            string captchaResponse = txtCaptcha.Text.Trim();
            string first = TextBox_FirstName.Text.Trim();
            string last = TextBox_LastName.Text.Trim();

            if (username.Length == 0 || password.Length == 0 || email.Length == 0)
            {
                lblError.Text = "Please enter a username, email, and a password.";
                return;
            }

            if (captchaResponse.IsNullOrWhiteSpace())
            {
                lblError.Text = "Captcha response cannot be empty.";
                return;
            }

            if (captchaResponse != Session["CaptchaAnswer"] as string)
            {
                // Captcha response is incorrect
                lblError.Text = "Captcha response is incorrect. Please try again.";
                return;
            } else
            {
                // Captcha response is correct
                Session.Remove("CaptchaAnswer");
            }



                // first check if this is a staff account 
                string storedHash = XMLStaffRepository.GetPasswordHashForUsername(username);

            if (storedHash != null)
            {
                lblError.Text = "Username is taken, please choose another username.";
                return;
            }

            // Try to create the account
            var playerService = new PlayerProfileService();
            CreatePlayerRequest request = new CreatePlayerRequest();
            request.Username = username;
            request.Password = PasswordHasher.GetHash(password);
            request.Email = email;
            request.Bio = TextBox_Bio.Text;
            request.FirstName = first;
            request.LastName = last;

            CreatePlayerProfileResponse response = playerService.CreatePlayer(request);

            if (response != null)
            {
                if (response.Success)
                {
                    // Profile was created
                    // Redirect the user back to whichever page bounced them here
                    FormsAuthentication.RedirectFromLoginPage(response.PlayerProfile.Username, false);
                }
                else
                {
                    // Display the errors if it failed
                    string messages = "";
                    foreach (string message in response.Message)
                    {
                        if(string.IsNullOrWhiteSpace(messages))
                        {
                            messages += message;
                        } else
                        {
                            messages += ", " + messages;
                        }
                    }
                    lblError.Text = "Error: " + messages;
                    return;
                }

            }
        }

        
    }
}