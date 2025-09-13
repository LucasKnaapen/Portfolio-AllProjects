using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace chess
{
    internal class ChessPieces
    {
        public string PieceName { get; set; }  // The name of the piece (e.g., "Pawn", "Rook")
        public bool IsWhite { get; set; }      // True for white pieces, false for black pieces
        public PictureBox PiecePictureBox { get; set; }  // PictureBox that represents the piece
        public int Row { get; set; }           // Row position on the board
        public int Col { get; set; }           // Column position on the board
        public List<MoveInstruction> MovementRules { get; set; } // Movement rules
        public bool HasMoved { get; set; }  // Whether the pawn has moved (used for limiting its movement)


        // Constructor
        public ChessPieces(string pieceName, bool isWhite, PictureBox piecePictureBox, int row, int col, List<MoveInstruction> movementRules)
        {
            PieceName = pieceName;
            IsWhite = isWhite;
            PiecePictureBox = piecePictureBox;
            Row = row;
            Col = col;
            MovementRules = movementRules ?? new List<MoveInstruction>();  // Ensure movement rules are never null
            HasMoved = false;  // By default, the piece hasn't moved
        }
        public class MoveInstruction
        {
            public string Direction { get; set; }  // E.g., "Up", "Down", "Left", "Right"
            public int Distance { get; set; }      // How far the piece can move in that direction

            // Constructor
            public MoveInstruction(string direction, int distance)
            {
                Direction = direction;
                Distance = distance;
            }
        }
    }
}