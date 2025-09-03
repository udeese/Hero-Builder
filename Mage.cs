// mage is a hero and it inherits properties and behavior
public class Mage : Hero
{
    // property thats unique to mage
    public string SpellType { get; set; }

    // constructor chaining to pass common data to base, and set mage specific data
    public Mage(string name, string heroType, int health, int attackPower, string spellType)
    : base(name, heroType, health, attackPower)
    {
        SpellType = spellType;
    }

    // override to include spell type in the info line
    public override void DisplayHeroInfo()
    {
        // Console.WriteLine($"Name: {Name} | Type: {HeroType} | Health: {Health} | AttackPower: {AttackPower} | Spell: {SpellType}");
        base.DisplayHeroInfo();
        Console.WriteLine($"Spell: {SpellType}");
    }

    // override general attack with mage one
    public override void PerformAttack(string target)
    {
        Console.WriteLine($"{Name} unleashes a {SpellType} bolt at {target} for {AttackPower} damage!");
    }

    // must implement abstract method, unique mage special
    public override void PerformSpecialAbility()
    {
        Console.WriteLine($"{Name} casts a powerful {SpellType} spell!");
    }
}