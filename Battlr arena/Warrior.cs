using Battlr_arena;
using System;
using System.Collections.Generic;
using System.Text;

class Warrior : Character
{
    public Warrior(string name) : base(name) { }
    public void HeavySlash() =>
        Console.WriteLine($"{Name} uses heavy slash");
}
