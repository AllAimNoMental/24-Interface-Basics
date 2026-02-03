using System;
using System.Collections.Generic;
using System.Text;

namespace Move
{
   interface IMovable
    {
        void Move();
    }
    class Player : IMovable 
    {
        public void Move()
        {
            Console.WriteLine("Move to the right");
        }
    }
    class Enemy : IMovable 
    {
        public void Move()
        {
            Console.WriteLine("Move to the left");
        }
    }
}
