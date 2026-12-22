using System;
using System.Collections.Generic;
using System.Text;

namespace Battlr_arena
{
    class Dragon : Character, IFlyable;
    {
        public Dragon(string name) : base(Name) { }

        public override void Attack() =>
        Console.WriteLine($"{Name} breathes fire ! ");

            public void Fly() { }
        Console.WriteLine($"{name} takes flight ! ");
       
    }
}
