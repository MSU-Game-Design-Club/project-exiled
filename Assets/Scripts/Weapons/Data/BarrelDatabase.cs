using System.Collections.Generic;
using UnityEngine;

namespace ProjectExiled
{

[CreateAssetMenu(menuName = "Weapons/Barrel Database")]
public class BarrelDatabase : ScriptableObject
{
    [SerializeField] private List<BarrelIdentity> barrels = new();

    public IReadOnlyList<BarrelIdentity> Barrels => barrels;

    /*
    public static readonly Dictionary<PistolType, Dictionary<string, BarrelIdentity>> Barrels = new()
    {
        [PistolType.HandCannon] = new()
        {
            ["BHC-001"] = new BarrelIdentity
            {
                BarrelId = "BHC-001",
                Name = "Black Hole",
                Manufacturer = Manufacturer.Alpha,
                Damage = 25f,
                ProjectileSpeed = 100f,
                Rarity = Rarity.Legendary,
                PistolType = PistolType.HandCannon,
            },
            ["BHC-002"] = new BarrelIdentity
            {
                BarrelId = "BHC-002",
                Name = "Pinpoint Cannon",
                Manufacturer = Manufacturer.Alpha,
                Damage = 20f,
                ProjectileSpeed = 90f,
                Rarity = Rarity.Epic,
                PistolType = PistolType.HandCannon,

            }
        },
        [PistolType.Revolver] = new()
        {
            ["BR-003"] = new BarrelIdentity
            {
                BarrelId = "BR-003",
                Name = "Sharpsight Revolver",
                Manufacturer = Manufacturer.Alpha,
                Damage = 15f,
                ProjectileSpeed = 150f,
                Rarity = Rarity.Rare,
                PistolType = PistolType.Revolver,

            }
        },
    };
    */
}
}