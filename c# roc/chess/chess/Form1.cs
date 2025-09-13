using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static chess.ChessPieces;

namespace chess
{
    public partial class Form1 : Form
    {
        private PictureBox[,] boardTiles;
        private const int tileSize = 80;        
        private int boardSize = 3; 
        private bool isWhiteTurn = true;        

        // List of chess pieces
        private List<ChessPieces> chessPieces = new List<ChessPieces>();

        private bool gameStarted = false;         

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateBoard();    
            SetupPieceDrag(); 
        }

        // Creates the game board by dynamically adding PictureBoxes for each tile.
        private void CreateBoard()
        {
            boardTiles = new PictureBox[boardSize, boardSize];

            for (int row = 0; row < boardSize; row++)
            {
                for (int col = 0; col < boardSize; col++)
                {
                    var tile = new PictureBox
                    {
                        Width = tileSize,
                        Height = tileSize,

                        Location = new Point(col * (tileSize + 5), row * (tileSize + 5)),
                        // Alternate colors to make a checkered board
                        BackColor = ((row + col) % 2 == 0) ? Color.White : Color.Black,
                        BorderStyle = BorderStyle.FixedSingle,
                        SizeMode = PictureBoxSizeMode.StretchImage
                    };

                    // Add the tile to the form controls and store in array
                    this.Controls.Add(tile);
                    boardTiles[row, col] = tile;

                    tile.AllowDrop = true;
                    tile.DragEnter += Tile_DragEnter;
                    tile.DragDrop += Tile_DragDrop;
                }
            }
        }

        // Set up drag events for each piece in the container gbxDanny.
        private void SetupPieceDrag()
        {
            foreach (Control control in gbxDanny.Controls)
            {
                if (control is PictureBox piecePictureBox)
                {
                    string pieceName = piecePictureBox.Name;
                    bool isWhite = pieceName.Contains("White");
                    string type = pieceName.Contains("Pawn") ? "Pawn" :
                                  pieceName.Contains("Rook") ? "Rook" :
                                  pieceName.Contains("Knight") ? "Knight" :
                                  pieceName.Contains("King") ? "King" :
                                  pieceName.Contains("Wizard") ? "Wizard" : "";

                    // Set up movement instructions for this piece.
                    List<MoveInstruction> movementRules = new List<MoveInstruction>();

                    // Pawn moves: one step in any cardinal direction (Up, Down, Left, Right).
                    if (type == "Pawn")
                    {
                        movementRules.Add(new MoveInstruction("Up", 1));
                        movementRules.Add(new MoveInstruction("Down", 1));
                        movementRules.Add(new MoveInstruction("Left", 1));
                        movementRules.Add(new MoveInstruction("Right", 1));
                    }
                    // King: one step in each direction including diagonals.
                    else if (type == "King")
                    {
                        movementRules.Add(new MoveInstruction("Up", 1));
                        movementRules.Add(new MoveInstruction("Down", 1));
                        movementRules.Add(new MoveInstruction("Left", 1));
                        movementRules.Add(new MoveInstruction("Right", 1));
                        movementRules.Add(new MoveInstruction("UpLeft", 1));
                        movementRules.Add(new MoveInstruction("UpRight", 1));
                        movementRules.Add(new MoveInstruction("DownLeft", 1));
                        movementRules.Add(new MoveInstruction("DownRight", 1));
                    }
                    // Rook: can move multiple steps in cardinal directions.
                    else if (type == "Rook")
                    {
                        for (int i = 1; i < boardSize; i++)
                        {
                            movementRules.Add(new MoveInstruction("Up", i));
                            movementRules.Add(new MoveInstruction("Down", i));
                            movementRules.Add(new MoveInstruction("Left", i));
                            movementRules.Add(new MoveInstruction("Right", i));
                        }
                    }
                    // Wizard: can move like a Rook plus diagonals.
                    else if (type == "Wizard")
                    {
                        for (int i = 1; i < boardSize; i++)
                        {
                            movementRules.Add(new MoveInstruction("Up", i));
                            movementRules.Add(new MoveInstruction("Down", i));
                            movementRules.Add(new MoveInstruction("Left", i));
                            movementRules.Add(new MoveInstruction("Right", i));
                            movementRules.Add(new MoveInstruction("UpLeft", i));
                            movementRules.Add(new MoveInstruction("UpRight", i));
                            movementRules.Add(new MoveInstruction("DownLeft", i));
                            movementRules.Add(new MoveInstruction("DownRight", i));
                        }
                    }
                    // Knight: "L" shaped moves are hard-coded with custom directions.
                    else if (type == "Knight")
                    {
                        movementRules.Add(new MoveInstruction("KnightUpLeft", 1));
                        movementRules.Add(new MoveInstruction("KnightUpRight", 1));
                        movementRules.Add(new MoveInstruction("KnightDownLeft", 1));
                        movementRules.Add(new MoveInstruction("KnightDownRight", 1));
                        movementRules.Add(new MoveInstruction("KnightLeftUp", 1));
                        movementRules.Add(new MoveInstruction("KnightLeftDown", 1));
                        movementRules.Add(new MoveInstruction("KnightRightUp", 1));
                        movementRules.Add(new MoveInstruction("KnightRightDown", 1));
                    }

                    // Create a ChessPieces object with its attributes and movement rules.
                    ChessPieces piece = new ChessPieces(type, isWhite, piecePictureBox, -1, -1, movementRules);
                    piece.HasMoved = false;
                    chessPieces.Add(piece);

                    piecePictureBox.MouseDown += Piece_MouseDown;
                }
            }
        }

        // Handles the mouse down event on a chess piece to start dragging it.
        private void Piece_MouseDown(object sender, MouseEventArgs e)
        {
            if (sender is PictureBox piecePictureBox)
            {
                // Identify the piece being dragged.
                var piece = chessPieces.FirstOrDefault(p => p.PiecePictureBox == piecePictureBox);
                if (piece != null)
                {
                    if (gameStarted)
                    {
                        if (piece.IsWhite != isWhiteTurn)
                        {
                            MessageBox.Show("It's not your turn!");
                            return;
                        }
                        HighlightValidMoves(piece);
                    }
                    else
                    {
                        // If the game hasn't started, only allow initial valid placements.
                        if (!piece.HasMoved)
                        {
                            HighlightValidPlacement(piece);
                        }
                    }
                }
                piecePictureBox.DoDragDrop(piecePictureBox, DragDropEffects.Move);
            }
        }

        // Event handler for when a dragged piece enters a tile.
        private void Tile_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        // Handles the piece being dropped onto a tile.
        private void Tile_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
            {
                var piecePictureBox = (PictureBox)e.Data.GetData(typeof(PictureBox));
                var targetTile = sender as PictureBox;

                if (targetTile != null)
                {
                    // Retrieve the piece associated with the PictureBox.
                    var piece = chessPieces.FirstOrDefault(p => p.PiecePictureBox == piecePictureBox);
                    if (piece != null)
                    {
                        int targetRow = targetTile.Location.Y / (tileSize + 5);
                        int targetCol = targetTile.Location.X / (tileSize + 5);

                        // If the target tile already holds a piece.
                        if (targetTile.Controls.Count > 0)
                        {
                            if (piece.PieceName == "Wizard")
                            {
                                var targetPiece = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == targetTile);
                                if (targetPiece != null && targetPiece.IsWhite == piece.IsWhite)
                                {
                                    // Store original tile of the Wizard.
                                    PictureBox wizardOriginalTile = boardTiles[piece.Row, piece.Col];

                                    int wizardRow = piece.Row, wizardCol = piece.Col;

                                    piece.Row = targetRow;
                                    piece.Col = targetCol;
                                    targetPiece.Row = wizardRow;
                                    targetPiece.Col = wizardCol;
                                    // Swap 
                                    MovePieceToTile(piece.PiecePictureBox, targetTile);
                                    MovePieceToTile(targetPiece.PiecePictureBox, wizardOriginalTile);

                                    RemoveHighlights();
                                    isWhiteTurn = !isWhiteTurn;
                                    return;
                                }
                            }
                            RemoveHighlights();
                            return;
                        }

                        // If it is the first move (i.e. piece hasn't moved yet) validate placement row.
                        if (!piece.HasMoved)
                        {
                            if ((piece.IsWhite && targetRow != boardSize - 1) || (!piece.IsWhite && targetRow != 0))
                            {
                                RemoveHighlights();
                                return;
                            }
                            piece.HasMoved = true;
                        }
                        else
                        {
                            if (targetTile.BackColor != Color.Green)
                            {
                                var originalTile = boardTiles[piece.Row, piece.Col];
                                RemoveHighlights();
                                MovePieceToTile(piecePictureBox, originalTile);
                                return;
                            }
                        }

                        // Set piece's new board position and move it.
                        piece.Row = targetRow;
                        piece.Col = targetCol;
                        MovePieceToTile(piecePictureBox, targetTile);
                        RemoveHighlights();

                        if (gameStarted)
                        {
                            isWhiteTurn = !isWhiteTurn;
                        }

                        CheckGameStart();

                        if (CheckThreeAdjacentSameColorInMiddleRows() ||
                            CheckThreeAdjacentSameColorVertical() ||
                            CheckThreeAdjacentSameColorDiagonal())
                        {
                            MessageBox.Show("Three adjacent pieces of the same color found!");
                        }
                    }
                }
            }
        }

        // Moves a piece’s PictureBox to the specified tile by adjusting its parent.
        private void MovePieceToTile(PictureBox piecePictureBox, PictureBox tile)
        {
            tile.Controls.Clear();
            tile.Controls.Add(piecePictureBox);
            piecePictureBox.Location = new Point(0, 0);
        }

        // Highlight valid placements before game start.
        // White pieces only placed on the last row, Black on the first row.
        private void HighlightValidPlacement(ChessPieces piece)
        {
            RemoveHighlights();

            if (piece.IsWhite)
            {
                for (int col = 0; col < boardSize; col++)
                {
                    // Ensure the tile is empty before highlighting it.
                    if (boardTiles[boardSize - 1, col].Controls.Count == 0)
                        boardTiles[boardSize - 1, col].BackColor = Color.Green;
                }
            }
            else
            {
                for (int col = 0; col < boardSize; col++)
                {
                    if (boardTiles[0, col].Controls.Count == 0)
                        boardTiles[0, col].BackColor = Color.Green;
                }
            }
        }

        // Highlights the valid moves of a piece based on its movement rules.
        private void HighlightValidMoves(ChessPieces piece)
        {
            RemoveHighlights();
            if (piece.PieceName == "Wizard")
            {
                for (int targetRow = 0; targetRow < boardSize; targetRow++)
                {
                    for (int targetCol = 0; targetCol < boardSize; targetCol++)
                    {
                        // Skip the tile where the Wizard currently is.
                        if (targetRow == piece.Row && targetCol == piece.Col)
                            continue;

                        // Check if the target tile is empty.
                        if (boardTiles[targetRow, targetCol].Controls.Count == 0)
                        {
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                        }
                        else
                        {
                            // There is a piece on this tile – retrieve it.
                            ChessPieces targetPiece = chessPieces.FirstOrDefault(
                                p => p.PiecePictureBox.Parent == boardTiles[targetRow, targetCol]);

                            // If the target piece is the same color, highlight for a potential swap.
                            if (targetPiece != null && targetPiece.IsWhite == piece.IsWhite)
                            {
                                boardTiles[targetRow, targetCol].BackColor = Color.Blue;
                            }
                        }
                    }
                }
            }
            // Rook’s valid moves: traverse straight lines until blocked.
            if (piece.PieceName == "Rook")
            {
                // Up direction
                for (int step = 1; piece.Row - step >= 0; step++)
                {
                    int targetRow = piece.Row - step;
                    int targetCol = piece.Col;
                    if (boardTiles[targetRow, targetCol].Controls.Count > 0)
                        break;
                    boardTiles[targetRow, targetCol].BackColor = Color.Green;
                }
                // Down direction
                for (int step = 1; piece.Row + step < boardSize; step++)
                {
                    int targetRow = piece.Row + step;
                    int targetCol = piece.Col;
                    if (boardTiles[targetRow, targetCol].Controls.Count > 0)
                        break;
                    boardTiles[targetRow, targetCol].BackColor = Color.Green;
                }
                // Left direction
                for (int step = 1; piece.Col - step >= 0; step++)
                {
                    int targetRow = piece.Row;
                    int targetCol = piece.Col - step;
                    if (boardTiles[targetRow, targetCol].Controls.Count > 0)
                        break;
                    boardTiles[targetRow, targetCol].BackColor = Color.Green;
                }
                // Right direction
                for (int step = 1; piece.Col + step < boardSize; step++)
                {
                    int targetRow = piece.Row;
                    int targetCol = piece.Col + step;
                    if (boardTiles[targetRow, targetCol].Controls.Count > 0)
                        break;
                    boardTiles[targetRow, targetCol].BackColor = Color.Green;
                }
            }
            else
            {
                // For all other pieces, use their defined movement rules.
                foreach (var move in piece.MovementRules)
                {
                    if (move.Direction == "Up")
                    {
                        int targetRow = piece.Row - move.Distance;
                        int targetCol = piece.Col;
                        if (targetRow >= 0 && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    else if (move.Direction == "Down")
                    {
                        int targetRow = piece.Row + move.Distance;
                        int targetCol = piece.Col;
                        if (targetRow < boardSize && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    else if (move.Direction == "Left")
                    {
                        int targetRow = piece.Row;
                        int targetCol = piece.Col - move.Distance;
                        if (targetCol >= 0 && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    else if (move.Direction == "Right")
                    {
                        int targetRow = piece.Row;
                        int targetCol = piece.Col + move.Distance;
                        if (targetCol < boardSize && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    // Diagonal moves
                    else if (move.Direction == "UpLeft")
                    {
                        int targetRow = piece.Row - move.Distance;
                        int targetCol = piece.Col - move.Distance;
                        if (targetRow >= 0 && targetCol >= 0 && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    else if (move.Direction == "UpRight")
                    {
                        int targetRow = piece.Row - move.Distance;
                        int targetCol = piece.Col + move.Distance;
                        if (targetRow >= 0 && targetCol < boardSize && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    else if (move.Direction == "DownLeft")
                    {
                        int targetRow = piece.Row + move.Distance;
                        int targetCol = piece.Col - move.Distance;
                        if (targetRow < boardSize && targetCol >= 0 && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    else if (move.Direction == "DownRight")
                    {
                        int targetRow = piece.Row + move.Distance;
                        int targetCol = piece.Col + move.Distance;
                        if (targetRow < boardSize && targetCol < boardSize && boardTiles[targetRow, targetCol].Controls.Count == 0)
                            boardTiles[targetRow, targetCol].BackColor = Color.Green;
                    }
                    // Special handling for Knight moves.
                    else if (move.Direction.StartsWith("Knight"))
                    {
                        HandleKnightMove(piece, move.Direction);
                    }
                }
            }
        }

        // Handles the distinct "L" moves for the Knight.
        private void HandleKnightMove(ChessPieces piece, string direction)
        {
            int targetRow = piece.Row;
            int targetCol = piece.Col;

            switch (direction)
            {
                case "KnightUpLeft":
                    targetRow -= 2;
                    targetCol -= 1;
                    break;
                case "KnightUpRight":
                    targetRow -= 2;
                    targetCol += 1;
                    break;
                case "KnightDownLeft":
                    targetRow += 2;
                    targetCol -= 1;
                    break;
                case "KnightDownRight":
                    targetRow += 2;
                    targetCol += 1;
                    break;
                case "KnightLeftUp":
                    targetRow -= 1;
                    targetCol -= 2;
                    break;
                case "KnightLeftDown":
                    targetRow += 1;
                    targetCol -= 2;
                    break;
                case "KnightRightUp":
                    targetRow -= 1;
                    targetCol += 2;
                    break;
                case "KnightRightDown":
                    targetRow += 1;
                    targetCol += 2;
                    break;
            }

            // Only highlight if within bounds and the target tile is empty.
            if (targetRow >= 0 && targetRow < boardSize &&
                targetCol >= 0 && targetCol < boardSize &&
                boardTiles[targetRow, targetCol].Controls.Count == 0)
            {
                boardTiles[targetRow, targetCol].BackColor = Color.Green;
            }
        }

        // Remove all highlights by resetting the tile colors to original.
        private void RemoveHighlights()
        {
            foreach (var tile in boardTiles)
            {
                int row = tile.Location.Y / (tileSize + 5);
                int col = tile.Location.X / (tileSize + 5);
                tile.BackColor = ((row + col) % 2 == 0) ? Color.White : Color.Black;
            }
        }

        // Check for the start of the game by ensuring pieces are placed in initial positions.
        private void CheckGameStart()
        {
            int blackCount = 0;
            int whiteCount = 0;

            // Count black pieces in the top row.
            for (int col = 0; col < boardSize; col++)
            {
                if (boardTiles[0, col].Controls.Count > 0)
                {
                    var piece = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[0, col]);
                    if (piece != null && !piece.IsWhite)
                        blackCount++;
                }
            }
            // Count white pieces in the bottom row.
            for (int col = 0; col < boardSize; col++)
            {
                if (boardTiles[boardSize - 1, col].Controls.Count > 0)
                {
                    var piece = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[boardSize - 1, col]);
                    if (piece != null && piece.IsWhite)
                        whiteCount++;
                }
            }
            // If both have 3 pieces, the game can start.
            if (blackCount == 3 && whiteCount == 3)
            {
                gameStarted = true;
                MessageBox.Show("Game Started!");
            }
        }

        // Check for three adjacent same-colored pieces in a horizontal (middle row) line.
        private bool CheckThreeAdjacentSameColorInMiddleRows()
        {
            for (int row = 1; row < boardSize - 1; row++)
            {
                for (int col = 0; col <= boardSize - 3; col++)
                {
                    if (boardTiles[row, col].Controls.Count > 0 &&
                        boardTiles[row, col + 1].Controls.Count > 0 &&
                        boardTiles[row, col + 2].Controls.Count > 0)
                    {
                        ChessPieces piece1 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row, col]);
                        ChessPieces piece2 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row, col + 1]);
                        ChessPieces piece3 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row, col + 2]);

                        if (piece1 != null && piece2 != null && piece3 != null &&
                            piece1.IsWhite == piece2.IsWhite && piece2.IsWhite == piece3.IsWhite)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Check for three adjacent same-colored pieces in a vertical line.
        private bool CheckThreeAdjacentSameColorVertical()
        {
            for (int col = 0; col < boardSize; col++)
            {
                for (int row = 0; row <= boardSize - 3; row++)
                {
                    if (boardTiles[row, col].Controls.Count > 0 &&
                        boardTiles[row + 1, col].Controls.Count > 0 &&
                        boardTiles[row + 2, col].Controls.Count > 0)
                    {
                        ChessPieces piece1 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row, col]);
                        ChessPieces piece2 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row + 1, col]);
                        ChessPieces piece3 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row + 2, col]);

                        if (piece1 != null && piece2 != null && piece3 != null &&
                            piece1.IsWhite == piece2.IsWhite && piece2.IsWhite == piece3.IsWhite)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Check for three adjacent same-colored pieces in diagonal lines.
        private bool CheckThreeAdjacentSameColorDiagonal()
        {
            // Check top-left to bottom-right diagonals.
            for (int row = 0; row <= boardSize - 3; row++)
            {
                for (int col = 0; col <= boardSize - 3; col++)
                {
                    if (boardTiles[row, col].Controls.Count > 0 &&
                        boardTiles[row + 1, col + 1].Controls.Count > 0 &&
                        boardTiles[row + 2, col + 2].Controls.Count > 0)
                    {
                        ChessPieces piece1 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row, col]);
                        ChessPieces piece2 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row + 1, col + 1]);
                        ChessPieces piece3 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row + 2, col + 2]);

                        if (piece1 != null && piece2 != null && piece3 != null &&
                            piece1.IsWhite == piece2.IsWhite && piece2.IsWhite == piece3.IsWhite)
                        {
                            return true;
                        }
                    }
                }
            }

            // Check top-right to bottom-left diagonals.
            for (int row = 0; row <= boardSize - 3; row++)
            {
                for (int col = 2; col < boardSize; col++)
                {
                    if (boardTiles[row, col].Controls.Count > 0 &&
                        boardTiles[row + 1, col - 1].Controls.Count > 0 &&
                        boardTiles[row + 2, col - 2].Controls.Count > 0)
                    {
                        ChessPieces piece1 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row, col]);
                        ChessPieces piece2 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row + 1, col - 1]);
                        ChessPieces piece3 = chessPieces.FirstOrDefault(p => p.PiecePictureBox.Parent == boardTiles[row + 2, col - 2]);

                        if (piece1 != null && piece2 != null && piece3 != null &&
                            piece1.IsWhite == piece2.IsWhite && piece2.IsWhite == piece3.IsWhite)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
