using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chesPiecesAreChesPieces
{
    internal class Board
    {
        private int horizontal = 0;
        private int vertical = 0;
        private string imageName = "";

        public Board(int c_horizotal, int c_vertical, string c_imageName) 
        {
            horizontal = c_horizotal;
            vertical = c_vertical;
            imageName = c_imageName;
        }

        public int GetHorizontal() { return horizontal; }
        public int GetVertical() { return vertical; }

        public string GetImageName() {  return imageName; }
    }
}
