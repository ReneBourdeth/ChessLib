using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChessClubClient;

namespace ChessControl
{
    public partial class ChessStatControl : UserControl
    {
        public ChessStatControl()
        {
            InitializeComponent();

            playerTime[0] = new TimeSpan(2, 0, 0);
            playerTime[1] = new TimeSpan(0, 5, 0);

            playerImage[0] = new PictureBox();
            playerImage[1] = new PictureBox();

            playerLabel[0] = new Label();
            playerLabel[1] = new Label();

            playerTimeTextBox[0] = new TextBox();
            playerTimeTextBox[1] = new TextBox();

            Controls.Add(playerImage[0]);
            Controls.Add(playerImage[1]);
            Controls.Add(playerLabel[0]);
            Controls.Add(playerLabel[1]);
            Controls.Add(playerTimeTextBox[0]);
            Controls.Add(playerTimeTextBox[1]);

            Resize += ChessStatControl_Resize;
        }

        private void ChessStatControl_Resize(object sender, EventArgs e)
        {
            //Controls.Remove(playerImage[0]);
            //Controls.Remove(playerImage[1]);
            //Controls.Remove(playerTimeTextBox[0]);
            //Controls.Remove(playerTimeTextBox[1]);
            //Controls.Remove(playerLabel[0]);
            //Controls.Remove(playerLabel[1]);
            Size(Width, Height);
            Invalidate();
        }

        private string NoLeadingFormat(TimeSpan timespan)
        {
            string returnString = timespan.ToString();
            if (timespan.Hours == 0)
            {
                returnString = String.Format("{0:D2}:{1:D2}", timespan.Minutes, timespan.Seconds);
                if (timespan.Minutes == 0)
                {
                    returnString = String.Format("{0:D2}", timespan.Seconds);
                }
            }
            return returnString;
        }

        public void Size(int width, int height)
        {
            // Create the boxes for the player images.
            //playerImage[0] = new PictureBox();
            //playerImage[1] = new PictureBox();

            int imageWidth = height;
            playerImage[0].Location = new Point(0, Padding.Top);
            playerImage[0].Width = imageWidth;
            playerImage[0].Height = imageWidth;
            playerImage[0].SizeMode = PictureBoxSizeMode.Zoom;

            int spaceAfterPicture = (int)(imageWidth * .05);
            int nextX = playerImage[0].Width + spaceAfterPicture;

            Font playerNameFont = new Font("Times New Roman", 16, FontStyle.Bold);
            Font timeFont = new Font("Times New Roman", 32, FontStyle.Bold);

            // playerLabel[0] = new Label();
            playerLabel[0].Text = playerName[0];
            playerLabel[0].Location = new Point(nextX, Padding.Top);
            // playerLabel[0].Height = height / 2;
            playerLabel[0].Width = width / 2 - playerImage[0].Width - Padding.Left;
            playerLabel[0].Font = playerNameFont;

            // playerLabel[1] = new Label();
            playerLabel[1].Text = playerName[1];

            int textWidth;
            int textHeight;
            int spaceAfterText = 5;
            using (Graphics g = CreateGraphics())
            {
                SizeF size = g.MeasureString(playerLabel[1].Text, playerNameFont, 1000);
                textWidth = (int)Math.Ceiling(size.Width) + spaceAfterText;
                textHeight = (int)Math.Ceiling(size.Height) + spaceAfterText;
            }

            int timeWidth;
            int timeHeight;
            using (Graphics g = CreateGraphics())
            {
                SizeF size = g.MeasureString("00:00:00", timeFont, 1000);
                timeWidth = (int)Math.Ceiling(size.Width);
                timeHeight = (int)Math.Ceiling(size.Height) + spaceAfterText;
            }

            int rightX = width - imageWidth - textWidth;

            // playerTimeTextBox[0] = new TextBox();
            playerTimeTextBox[0].Location = new Point(nextX, textHeight);
            playerTimeTextBox[0].Width = timeWidth;
            playerTimeTextBox[0].Height = timeHeight;
            playerTimeTextBox[0].Font = timeFont;
            playerTimeTextBox[0].Text = NoLeadingFormat(playerTime[0]);
            playerTimeTextBox[0].ReadOnly = true;
            playerTimeTextBox[0].BorderStyle = BorderStyle.None;

            int rightTimeTextBoxX = width - imageWidth - timeWidth - spaceAfterText;
            //playerTimeTextBox[1] = new TextBox();
            playerTimeTextBox[1].Location = new Point(rightTimeTextBoxX, textHeight);
            playerTimeTextBox[1].Width = timeWidth;
            playerTimeTextBox[1].Height = timeHeight;
            playerTimeTextBox[1].Font = timeFont;
            playerTimeTextBox[1].Text = NoLeadingFormat(playerTime[1]);
            playerTimeTextBox[1].ReadOnly = true;
            playerTimeTextBox[1].BorderStyle = BorderStyle.None;
            playerTimeTextBox[1].TextAlign = HorizontalAlignment.Right;

            playerLabel[1].Location = new Point(rightX, Padding.Top);
            // playerLabel[1].Height = height / 2;
            playerLabel[1].Width = textWidth;
            playerLabel[1].Font = playerNameFont;

            playerImage[1].Location = new Point(width - imageWidth, Padding.Top);
            playerImage[1].Width = imageWidth;
            playerImage[1].Height = imageWidth;
            playerImage[1].SizeMode = PictureBoxSizeMode.Zoom;

            playerImage[0].Image = Resource1.defaultPlayer1;
            playerImage[1].Image = Resource1.defaultPlayer2;
            // Controls.Add(playerImage[0]);
            // Controls.Add(playerImage[1]);
            // Controls.Add(playerLabel[0]);
            // Controls.Add(playerLabel[1]);
            // Controls.Add(playerTimeTextBox[0]);
            // Controls.Add(playerTimeTextBox[1]);
        }

        const int nPlayers = 2;
        PictureBox[] playerImage = new PictureBox[nPlayers];
        public string[] playerName = new string[nPlayers] { "Beth Harmon", "Benny Watts" };
        public TimeSpan[] playerTime = new TimeSpan[nPlayers];
        public TextBox[] playerTimeTextBox = new TextBox[nPlayers];
        private Label[] playerLabel = new Label[nPlayers];

        private void ChessStatControl_Load(object sender, EventArgs e)
        {
            Size(Width, Height);
        }
    }
}
