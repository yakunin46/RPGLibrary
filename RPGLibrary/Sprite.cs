using System;
using System.Collections.Generic;
using System.Text;

namespace RPGLibrary
{
    public class Sprite
    {
        public int atlasNumber;
        public int grid_x;
        public int grid_y;
        public Sprite(int atlasNumber, int grid_x, int grid_y)
        {
            this.atlasNumber = atlasNumber;
            this.grid_x = grid_x;
            this.grid_y = grid_y;
        }
    }
}
