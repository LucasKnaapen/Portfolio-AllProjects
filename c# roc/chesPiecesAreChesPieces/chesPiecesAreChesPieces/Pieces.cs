using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chesPiecesAreChesPieces
{
    internal class Pieces
    {
        private string name = "";
        private string moveOptions = "";
        private int curHor, curVert, newHor, newVert;

        public Pieces(string c_name)
        {
            name = c_name;
        }

        public void SetLocation(int _newHor, int _newVert)
        {
            curHor = _newHor;
            curVert = _newVert;
        }

        public string GetMoveOptions(int _newHor, int _newVert)
        {
            newHor = _newHor;
            newVert = _newVert;
            moveOptions = "";

            switch (name)
            {
                case "Rook":
                    if (((_newHor == curHor) || (_newVert == curVert)) && !(_newHor == curHor && _newVert == curVert))
                    {
                        moveOptions = $"{_newHor}{_newVert}";
                    }
                    break;
                case "Knight":
                    // Paard bewegingen (L-vorm)
                    int[] horizontalMoves = { 2, 2, -2, -2, 1, 1, -1, -1 };
                    int[] verticalMoves = { 1, -1, 1, -1, 2, -2, 2, -2 };

                    for (int i = 0; i < 8; i++)
                    {
                        int newHor = curHor + horizontalMoves[i];
                        int newVert = curVert + verticalMoves[i];

                        // Zorg ervoor dat de nieuwe positie binnen de 3x3 grid valt
                        if (newHor >= 1 && newHor <= 3 && newVert >= 1 && newVert <= 3)
                        {
                            moveOptions += $"{newHor}{newVert}";
                        }
                    }
                    break;
                default:
                    break;
            }
            return moveOptions;
        }

        public void MoveRook()
        {
            int temp_hor = Math.Abs(newHor - curHor);
            int temp_ver = Math.Abs(newVert - curVert);

            if (temp_ver == 2 || temp_ver == 1)
            {
                if (temp_hor == 0)
                {
                    moveOptions = $"{newHor}{newVert}";
                }
            }
        }
    }
}
