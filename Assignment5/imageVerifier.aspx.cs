using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5
{
    // Matthew Blaire
    public partial class imageVerifier : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string answer = randomString(6);
            Session["CaptchaAnswer"] = answer;
            GetImage(answer);
        }

        public string randomString(int length)
        {
            char[] alphabet = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
            'o', 'p', 'q', 'r', 's', 't','u', 'v', 'w', 'x', 'y', 'z', '0', '1', '2', '3','4','5','6','7','8','9','0'};
            Random rand = new Random();
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                var choice = rand.Next(alphabet.Length);
                var randomChar = alphabet[choice];
                builder.Append(randomChar);
            }

            return builder.ToString();
            
        }

        // Image and String generation from Service-Oriented Computing and System Integration: Software, IoT, Big Data, and AI as Services
        public Stream GetImage(string myString)
        {
            Context.Response.ContentType = "image/jpeg";
            int mapWidth = (int)(myString.Length * 25); // create bitmap
            Bitmap bMap = new Bitmap(mapWidth, 40); // based on string length
            Graphics graph = Graphics.FromImage(bMap);
            graph.Clear(Color.Azure); // background color
            graph.DrawRectangle(new Pen(Color.LightBlue, 0), 0, 0, bMap.Width - 1, bMap.Height - 1); // Draw a frame

            Random rand = new Random();
            Pen badPen = new Pen(Color.LightGreen, 0);
            for (int i = 0; i < 100; i++)
            {
                int x = rand.Next(1, bMap.Width - 1);
                int y = rand.Next(1, bMap.Height - 1);
                graph.DrawRectangle(badPen, x, y, 4, 3);
                graph.DrawEllipse(badPen, x, y, 2, 3);
            }
            char[] charString = myString.ToCharArray();
            Font font = new Font("Boopee", 18, FontStyle.Bold);
            Color[] clr = { Color.Black, Color.Red, Color.DarkViolet, Color.Green, Color.DarkOrange, Color.Brown, Color.DarkGoldenrod, Color.Plum };
            // Draw the characters in thestring onto the graphics object
            for (int i = 0; i < myString.Length; i++)
            {
                int d = rand.Next(20, 25); // distance between chars
                int p = rand.Next(1, 15); // up and down pos
                int c = rand.Next(0, 7); // randomly choose a color
                string strl = Convert.ToString(charString[i]); // char-string
                Brush b = new System.Drawing.SolidBrush(clr[c]);
                graph.DrawString(strl, font, b, 1 + i * d, p);
            }
            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            bMap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            ms.Position = 0;
            graph.Dispose();
            bMap.Dispose();
            Context.Response.OutputStream.Write(ms.ToArray(), 0, ms.Capacity);
            return ms;

        }
    }
}