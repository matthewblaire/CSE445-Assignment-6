using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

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


        }

        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            FormsAuthentication.RedirectToLoginPage();
        }
    }
}