using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labyrinth
{
    class Player
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Player(int x, int y)
        {
            X = x;
            Y = y;
        }
        public Player Move(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
            return this;
        }
    }
}
