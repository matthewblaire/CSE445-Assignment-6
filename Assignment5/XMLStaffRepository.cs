using Hasher;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Hosting;
using System.Xml.Linq;

namespace Assignment5
{
    // Matthew Blaire: XML Repository for staff users
    public static class XMLStaffRepository
    {
        private static string FilePath = HostingEnvironment.MapPath("~/App_Data/Staff.xml");
        public static string GetPasswordHashForUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException("Staff.xml is not present.", FilePath);
            }

            
            XDocument document = XDocument.Load(FilePath);

            // get the first entry with a matching username and return its password hash for comparison
            XElement account = document.Root.Elements("Staff").FirstOrDefault(test => (string)test.Element("Username") == username); 

            return account == null ? null : (string)account.Element("PasswordHash");
        }

        public static bool UsernameIsStaff(string username)
        {
            return GetPasswordHashForUsername(username) != null;
        }

        public static bool CreateStaffAccount(string username, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(passwordHash))
            {
                return false;
            }

            if (UsernameIsStaff(username))
            {
                return false;
            }

            XDocument document = XDocument.Load(FilePath);

            XElement newStaff = new XElement("Staff",
                new XElement("Username", username),
                new XElement("PasswordHash", passwordHash)
            );

            document.Root.Add(newStaff);
            document.Save(FilePath);

            return true;
        }

        public static List<string> GetAllStaffUsernames()
        {
            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException("Staff.xml is not present.", FilePath);
            }

            XDocument document = XDocument.Load(FilePath);

            return document.Root.Elements("Staff")
                .Select(staff => (string)staff.Element("Username"))
                .Where(username => !string.IsNullOrWhiteSpace(username))
                .ToList();
        }
    }
}