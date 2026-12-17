namespace ProjectExiled;
using System;
using System.Collections.Generic;
/*
Enums for reference:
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
*/
public static class BarrelDatabase
{
    public static readonly Dictionary<PistolType, Dictionary<string, BarrelIdentity>> Barrels = new()// add drop weight to barrels
    {
        [PistolType.HandCannon] = new()
        {
            ["BHC-001"] = new BarrelIdentity //unique barrel implementation
            {
                BarrelId = "BHC-001",
                Name = "Black Hole",//unique weapon that does not conform to typical naming conventions
                Manufacturer = Manufacturer.Alpha,
                Damage = 25f,
                ProjectileSpeed = 100f,
                Rarity = Rarity.Legendary,
                PistolType = PistolType.HandCannon,
            },
            ["BHC-002"] = new BarrelIdentity
            {
                BarrelId = "BHC-002",
                Name = "Pinpoint Cannon",//pinpoint may refer to Alpha hand cannon since they embody precision, Revolver to pistol type
                Manufacturer = Manufacturer.Alpha,
                Damage = 20f,
                ProjectileSpeed = 90f,
                Rarity = Rarity.Epic,
                PistolType = PistolType.HandCannon,

            }
        },
        [PistolType.Revolver] = new()
        {
            ["BR-003"] = new BarrelIdentity //typical barrel implementation
            {
                BarrelId = "BR-003",
                Name = "Sharpsight Revolver",//spitfire nay refer to mag with firerate boost, Sharpsight may refer to Alpha revolver since they embody precision, Revolver to pistol type
                Manufacturer = Manufacturer.Alpha,
                Damage = 15f,
                ProjectileSpeed = 150f,
                Rarity = Rarity.Rare,
                PistolType = PistolType.Revolver,

            }
        },
    };
}