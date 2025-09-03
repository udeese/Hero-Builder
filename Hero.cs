// class that represents hero
// abstract cannot be created directly
// defines the shared shape and behavior for the heroes
public abstract class Hero
{
    // these are the private backing fields
    // only property setters can change them
    private int _health; // actual number that holds current health
    private int _attackPower; // actual number that holds attack power

    // public properties
    // auto property
    public string Name { get; set; } // hero display name

    // auto property for heroes role
    public string HeroType { get; set; }

    // full property
    // controls get and set for validation
    public int Health
    {
        get => _health; // when Hero.Health is read, it returns private field
        set // when Hero.Health is written equal to X then this code runs
        {
            // make sure value falls in between 0 to 100
            if (value < 0 || value > 100)
            {
                // prints error and set to 0 if invalid
                Console.WriteLine("Invalid Health. Must be between 0 and 100. Setting to 0.");
                _health = 0;
            }
            else
            {
                _health = value; // valid then store it
            }
        }
    }

    // full property with validation for AttackPower
    public int AttackPower
    {
        get => _attackPower; // current attack power
        set
        {
            // must be at least 1
            if (value <= 0)
            {
                Console.WriteLine("Invalid AttackPower. Must be > 0. Setting to 1.");
                _attackPower = 1; // cuts off at 0
            }
            else
            {
                _attackPower = value; // if valid then store
            }
        }
    }

    // how a hero is created
    // parameterless constructor( a constructor that does not take parameters to allow
    // creation of objects w/o arguments)
    // default hero with starter values
    public Hero()
    {
        Name = "Unknown Hero";
        HeroType = "Adventurer";
        Health = 100; // goes through Health property
        AttackPower = 10; // goes through AttackPower property
    }

    // parameterized constructor (takes arguments to initialize objects w/ values, more control)
    public Hero(string name, string heroType, int health, int attackPower)
    {
        Name = name;
        HeroType = heroType;
        Health = health;
        AttackPower = attackPower;
    }

    // member methods
    // prints a summary of heroes current state
    // virtual so derived classes can override to customize the print
    public virtual void DisplayHeroInfo()
    {
        // string interpolation to insert property values into the message
        Console.WriteLine($"Name: {Name} | Type: {HeroType} | Health: {Health} | AttackPower: {AttackPower}");
    }

    // apply damage to heroes, but health won't drop below 0
    // virtual to customize damage rules
    public virtual void TakeDamage(int damageAmount)
    {
        if (damageAmount < 0) damageAmount = 0; // negative amounts aren't valid, so it will be 0
        int remaining = Health - damageAmount; // calculates health after taking damage
        if (remaining < 0) remaining = 0; // cuts off at 0 so cant go negative
        Health = remaining; // validation will still run because its being assigned through the property
        Console.WriteLine($"{Name} took {damageAmount} damage. Health: {Health}"); // prints message
    }

    // print attack action using current AttackPower
    public virtual void PerformAttack(string target)
    {
        Console.WriteLine($"{Name} the {HeroType} attacks {target} with {AttackPower} damage!");
    }

    // abstract so no implementation. every derived hero must implement this
    public abstract void PerformSpecialAbility();
}
