
IFlyable p1 =new Warrior();
IFlyable p2 = new Mage();
  p1.Attack();
        p2.Attack();

interface IFlyable
{
    void Attack();
}

class Character : IFlyable
{

    public string name;
    public int health;
    public int level;

    public virtual void Attack()
    {
        Console.WriteLine("Character attack");
    }
}

class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Warrior attack with sword");
    }

}

class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine("Mage attack with magic");
    }
}

