using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Assignment6;
using Hasher;

namespace TryItApplication
{
    public partial class PlayerProfileServiceTryIt : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CreatePlayerTable();
            if(Application["SessionCount"] != null)
                Label_NumSessions.Text = Application["SessionCount"].ToString();
        }

        /// <summary>
        /// Button submission for adding new player profile to list.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Button_NewPlayer_Submit_Click(object sender, EventArgs e)
        {

            PlayerProfileService svc = new PlayerProfileService();
            CreatePlayerRequest request = new CreatePlayerRequest();
            request.FirstName = TextBox_FirstName.Text;
            request.LastName = TextBox_LastName.Text;
            request.Email = TextBox_Email.Text;
            request.Password = PasswordHasher.GetHash(TextBox_Password.Text);
            request.Username = TextBox_Username.Text;
            request.Bio = TextBox_PlayerBio.Text;
            request.FavoriteGames = CheckBoxList_FavoriteGames.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Text).ToArray();
            CreatePlayerProfileResponse response = svc.CreatePlayer(request);

            if (!response.Success)
            {
                Label_PlayerCreateErrors.ForeColor = Color.Red;
                Label_PlayerCreateErrors.Visible = true;
                string errors = "";
                foreach (string str in response.Message)
                {
                    errors += str + "<br />";
                }
                Label_PlayerCreateErrors.Text = errors;
            }
            else
            {
                Label_PlayerCreateErrors.ForeColor = Color.Green;
                Label_PlayerCreateErrors.Visible = true;
                Label_PlayerCreateErrors.Text = "Success";
                AddPlayerToPlayerTable(response.PlayerProfile);
            }       
        }

        /// <summary>
        /// Delete profile button submission for deleting player profile
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Button_DeleteProfile_Click(object sender, EventArgs e)
        {

            PlayerProfileService svc = new PlayerProfileService();
            string guid = FindGuidByUsername(TextBox_DeletePlayer.Text);

            if (guid != null)
            {
                svc.DeletePlayerById(guid);
                RemovePlayerFromPlayerTable(TextBox_DeletePlayer.Text);
            }
        }

        /// <summary>
        /// Helper function to find Guid by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        string FindGuidByUsername(string username)
        {
            foreach (TableRow row in Table_Players.Rows)
            {
                // column 0 = username, column 3 = guid
                if (row.Cells[0].Text == username)
                {
                    return row.Cells[3].Text;
                }
            }
            return null;
        }

        /// <summary>
        /// Helper function to remove player from player table
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        bool RemovePlayerFromPlayerTable(string username)
        {
            foreach (TableRow row in Table_Players.Rows)
            {
                if (row.Cells[0].Text == username)
                {
                    Table_Players.Rows.Remove(row);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Helper function to add player to player table
        /// </summary>
        /// <param name="profile"></param>
        void AddPlayerToPlayerTable(PlayerProfile profile)
        {
            TableRow row = new TableRow();
            TableCell cell_username = new TableCell();
            TableCell cell_name = new TableCell();
            TableCell cell_email = new TableCell();
            TableCell cell_guid = new TableCell();
            TableCell cell_games = new TableCell();
            TableCell cell_bio = new TableCell();

            cell_name.Text = profile.FirstName + " " + profile.LastName;
            cell_email.Text = profile.Email;
            cell_username.Text = profile.Username;
            cell_guid.Text = profile.PlayerId.ToString();
            cell_games.Text = string.Join(",", profile.FavoriteGames);
            cell_bio.Text = profile.Bio;

            row.Cells.Add(cell_username);
            row.Cells.Add(cell_name);
            row.Cells.Add(cell_email);
            row.Cells.Add(cell_guid);
            row.Cells.Add(cell_games);
            row.Cells.Add(cell_bio);

            Table_Players.Rows.Add(row);
        }

        /// <summary>
        /// Function to create player table upon page load
        /// </summary>
        void CreatePlayerTable()
        {

            PlayerProfileService svc = new PlayerProfileService();
            List<PlayerProfile> profiles = svc.GetAllPlayerProfiles();

            // Top row of table
            TableRow row_top = new TableRow();

            // Username
            TableCell cell_usernames = new TableCell();
            cell_usernames.Text = "Username";
            row_top.Cells.Add(cell_usernames);

            // Names
            TableCell cell_playernames = new TableCell();
            cell_playernames.Text = "Name";
            row_top.Cells.Add(cell_playernames);

            // Email
            TableCell cell_emails = new TableCell();
            cell_emails.Text = "Email";
            row_top.Cells.Add(cell_emails);

            //ID's
            TableCell cell_guids = new TableCell();
            cell_guids.Text = "ID";
            row_top.Cells.Add(cell_guids);

            TableCell cell_games = new TableCell();
            cell_games.Text = "Favorite Games";
            row_top.Cells.Add(cell_games);

            TableCell cell_bios = new TableCell();
            cell_bios.Text = "Bio";
            row_top.Cells.Add(cell_bios);



            Table_Players.Rows.Add(row_top);
            foreach (PlayerProfile profile in profiles)
            {
                TableRow row = new TableRow();

                TableCell cell_username = new TableCell();
                TableCell cell_name = new TableCell();
                TableCell cell_email = new TableCell();
                TableCell cell_guid = new TableCell();
                TableCell cell_favGames = new TableCell();
                TableCell cell_bio = new TableCell();

                cell_name.Text = profile.FirstName + " " + profile.LastName;
                cell_email.Text = profile.Email;
                cell_username.Text = profile.Username;
                cell_guid.Text = profile.PlayerId.ToString();
                cell_favGames.Text = string.Join(",", profile.FavoriteGames);
                cell_bio.Text = profile.Bio;

                row.Cells.Add(cell_username);
                row.Cells.Add(cell_name);
                row.Cells.Add(cell_email);
                row.Cells.Add(cell_guid);
                row.Cells.Add(cell_favGames);
                row.Cells.Add(cell_bio);

                Table_Players.Rows.Add(row);
            }
        }

        protected void CheckBoxList_FavoriteGames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Helper function to format time
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        /*
        string FormatTime(MutableDateTime dt)
        {
            return $"{dt.Month:00}/{dt.Day:00}/{dt.Year} {dt.Hour:00}:{dt.Minute:00} {dt.Period}";
        }*/

        /// <summary>
        /// Helper functinon to get playername by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        string GetPlayerNameByUsername(string username)
        {
            for (int i = 1; i < Table_Players.Rows.Count; i++)
            {
                if (Table_Players.Rows[i].Cells[0].Text == username)
                    return Table_Players.Rows[i].Cells[1].Text;
            }
            return username;
        }

        /// <summary>
        /// Helper function to get player id by username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        string GetPlayerIdByUsername(string username)
        {
            for (int i = 1; i < Table_Players.Rows.Count; i++)
            {
                if (Table_Players.Rows[i].Cells[0].Text == username)
                    return Table_Players.Rows[i].Cells[3].Text;
            }
            return null;
        }

        protected void Button_HashPassword_Click(object sender, EventArgs e)
        {
            if (TextBox_PassToHash.Text != null && TextBox_PassToHash.Text != "")
            {
                TextBox_HashedPass.Text = PasswordHasher.GetHash(TextBox_PassToHash.Text);
            }
        }

        protected void Button_VerifyHash_Click(object sender, EventArgs e)
        {
            if (TextBox_VerifyHash != null 
                && TextBox_VerifyHash.Text != ""
                && TextBox_VerifyPass != null
                && TextBox_VerifyPass.Text != "")
            {
                bool pass = PasswordHasher.VerifyHash(TextBox_VerifyPass.Text, TextBox_VerifyHash.Text);
                Label_PassedHashVerify.Text = "Status: " + pass.ToString();
            }
        }
    }
}