using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChessControl;

namespace ChessClubClient
{
    public partial class ChessBoardForm : Form
    {
        public ChessBoardForm()
        {
            InitializeComponent();
            Text = "University of Lynchburg Chess Club";

            Width = 800;
            Height = 800;

            int topMargin = menuStrip1.Height;
            int bottomMargin = topMargin;
            int leftMargin = bottomMargin;
            int rightMargin = leftMargin;

            chessControl.Location = new Point(topMargin, bottomMargin);
            chessControl.Width = ClientRectangle.Width - leftMargin - rightMargin;
            chessControl.Height = ClientRectangle.Height - topMargin - bottomMargin;
            chessControl.Margin = new Padding(10, 10, 10, 10);
            chessControl.SetSize();
            Controls.Add(chessControl);

            Resize += ChessBoardForm_Resize;
            DoubleBuffered = true;

        }

        private void ChessBoardForm_Resize(object sender, EventArgs e)
        {
            int topMargin = menuStrip1.Height;
            int bottomMargin = topMargin;
            int leftMargin = bottomMargin;
            int rightMargin = leftMargin;

            chessControl.Location = new Point(topMargin, bottomMargin);
            chessControl.Width = ClientRectangle.Width - leftMargin - rightMargin;
            chessControl.Height = ClientRectangle.Height - topMargin - bottomMargin;
            chessControl.Margin = new Padding(10, 10, 10, 10);
            chessControl.SetSize();
            Invalidate();
        }

        private ChessCompositeControl chessControl = new ChessCompositeControl();

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chessControl.SetupBoard();
        }
    }
}
