//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ChessLib
//{
//    public class EnPassant:IPiece                        
//    {
//        //public override MoveType Type => MoveType.EnPassant;
//        public override SequencePosition FromPos { get; }
//        public override SequencePosition ToPos { get; }

//        public Color _color => throw new NotImplementedException();

//        public string _abrev => throw new NotImplementedException();

//        private readonly SequencePosition CapturePos;

//        public bool CanMove(IBoardLocation source, IBoardLocation destination, bool isCapture)
//        {
//            throw new NotImplementedException();
//        }

//        public bool CanMove(IBoardLocation source, IBoardLocation destination, IChessState state)
//        {
//            throw new NotImplementedException();
//        }
//        public EnPassant(SequencePosition from, SequencePosition to) { 
//            FromPos = from;
//            ToPos = to;
//            CapturePos = new SequencePosition(from.Row, to.Column);
//        }
//    }
//}
