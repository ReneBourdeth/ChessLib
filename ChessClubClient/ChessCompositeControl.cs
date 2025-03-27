using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChessControl
{
    public partial class ChessCompositeControl : UserControl
    {
        private const int nRows = 8;
        public ChessCompositeControl()
        {
            InitializeComponent();
            ResizeRedraw = true;
            // Resize += ChessCompositeControl_Resize;
        }

        public void SetSize()
        {
            // int statHeight = (int)(Height * (1.0 / (nRows + 1)));
            int statHeight = 0;
            int topMargin = Margin.Top;
            int bottomMargin = Margin.Left;
            int leftMargin = Margin.Bottom;
            int rightMargin = Margin.Right;
            int componentMargin = (int) (statHeight * .05);
            int componentWidth = Width - leftMargin - rightMargin;
            int width = componentWidth;
            int boardHeight = Height - statHeight - topMargin - bottomMargin - componentMargin;
            int minDimension = Math.Min(width, boardHeight);

            //_statControl.Width = minDimension;
            //_statControl.Height = statHeight;
            // _statControl.Size(minDimension, statHeight);
            //_statControl.Location = new Point(leftMargin, topMargin);
            // Controls.Add(_statControl);

            _boardControl.Width = minDimension;
            _boardControl.Height = minDimension;
            _boardControl.Location = new Point(leftMargin, statHeight + topMargin + componentMargin);
            Controls.Add(_boardControl);
        }

        private void ChessCompositeControl_Resize(object sender, EventArgs e)
        {
            // SetSize();
        }

        public void SetupBoard()
        {
            _boardControl.SetupBoard();
        }

        private ChessStatControl _statControl = new ChessStatControl();
        private ChessBoardControl _boardControl = new ChessBoardControl();
    }
}
