// warrior is a hero so it inherits the shared properties and behavior
public class Warrior : Hero
{
    // property unique to warrior
    public string WeaponType { get; set; }

    // constructor chaining, pass base hero data to hero constructor
    public Warrior(string name, string heroType, int health, int attackPower, string weaponType)
    : base(name, heroType, health, attackPower)
    {
        WeaponType = weaponType;
    }

    // override to add warrior info while reusing base line
    public override void DisplayHeroInfo()
    {
        // can reuse base info to add more or just print it
        // prints a custom line that includes weapontype
        // Console.WriteLine($"Name: {Name} | Type: {HeroType} | Health: {Health} | AttackPower: {AttackPower} | Weapon: {WeaponType}");
        base.DisplayHeroInfo(); // prints name, type, health and attack power
        Console.WriteLine($"Weapon: {WeaponType}"); // adds warrior detail
    }

    // override general attack with warrior one
    public override void PerformAttack(string target)
    {
        Console.WriteLine($"{Name} charges at {target} with their {WeaponType} for {AttackPower} damage!");
    }

    // must implement  abstract method, unique warrior special
    public override void PerformSpecialAbility()
    {
        Console.WriteLine($"{Name} lunges forward, piercing their enemy with a precise {WeaponType} thrust!");
    }
}