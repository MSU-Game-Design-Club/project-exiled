namespace ProjectExiled
{

using System;
    public enum Manufacturer
    {
        None = 0,
        Alpha = 1,
        Beta = 2,
        Charlie = 3,
        Delta = 4,
        Echo = 5,
    }
    public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
    Exotic
}

public class Gun
{

    public enum StatType //Not sure if I'll need these
    {
        Damage,
        //Accuracy,
        Range,//determines distance projecticle can travel before it despawns
        FireRate,
        ReloadSpeed,
        CriticalHitChance,//determines chance of critical hit
        FreeBulletChance,//determines chance of bullet not consuming ammo
        ShinyChance,
        WeaponSwapSpeed,//determines how quickly the player can switch to another weapon
        SplashIntensity,//determines rate of damage falloff over distance
        ProjectileSpeed,//determines how fast the projectile travels
        ProjectileSize,//determines size of projectile
        PrjectileCount,//determines how many projectiles are fired per shot
        ProjectileSpread,//determines how much the projectiles spread out when fired        
    }
    public enum ProjectileType//determines what type of projectile is fired
    {
        HighVelocityRound,
        StandardRound,
        HitscanRound,
        SpecialRound,
    }
    public enum ProjectileEffect//determines what effect the projectile has on impact
    {
        //creative decision, could use elemental effects, etc.
    }
    public Manufacturer Barrel { get; set; }
    public Manufacturer Magazine { get; set; }
    public Manufacturer Grip { get; set; }
    public Gun(Manufacturer barrel, Manufacturer magazine, Manufacturer grip)
    {
        Barrel = barrel;
        Magazine = magazine;
        Grip = grip;
        //barrelId = 0;
    }


    public void ShowGunExample()
    {
        switch (Barrel)
        {
            case Manufacturer.Alpha:
                Console.WriteLine("Alpha Barrel");
                break;
            case Manufacturer.Beta:
                Console.WriteLine("Beta Barrel");
                break;

            case Manufacturer.Charlie:
                Console.WriteLine("Charlie Barrel");
                break;

            case Manufacturer.Delta:
                Console.WriteLine("Delta Barrel");
                break;

            case Manufacturer.Echo:
                Console.WriteLine("Echo Barrel");
                break;
            default:
                Console.WriteLine("Unknown Barrel");
                break;
        }
        switch (Magazine)
        {
            case Manufacturer.Alpha:
                Console.WriteLine("Alpha Magazine");
                break;

            case Manufacturer.Beta:
                Console.WriteLine("Beta Magazine");
                break;

            case Manufacturer.Charlie:
                Console.WriteLine("Charlie Magazine");
                break;

            case Manufacturer.Delta:
                Console.WriteLine("Delta Magazine");
                break;

            case Manufacturer.Echo:
                Console.WriteLine("Echo Magazine");
                break;

            default:
                Console.WriteLine("Unknown Magazine");
                break;
        }
        switch (Grip)
        {
            case Manufacturer.Alpha:
                Console.WriteLine("Alpha Grip");
                break;

            case Manufacturer.Beta:
                Console.WriteLine("Beta Grip");
                break;

            case Manufacturer.Charlie:
                Console.WriteLine("Charlie Grip");
                break;

            case Manufacturer.Delta:
                Console.WriteLine("Delta Grip");
                break;

            case Manufacturer.Echo:
                Console.WriteLine("Echo Grip");
                break;

            default:
                Console.WriteLine("Unknown Grip");
                break;
        }
    }

    public void Shoot()
    {
        Console.WriteLine("gun fired");
    }

    public void Reload()
    {
        Console.WriteLine("gun reloaded");
    }
}
// Example gun: Name = "Spitfire Sharpsight Revolver" 
// Spitfire nay refer to mag with firerate boost, 
// Sharpsight may refer to Alpha since they embody precision, 
// Revolver to pistol type
}