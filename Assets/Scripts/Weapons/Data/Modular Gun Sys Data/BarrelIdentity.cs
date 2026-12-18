namespace ProjectExiled
{
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Barrel")]
public class BarrelIdentity : ScriptableObject//add drop weight and generate barrel function
{
    // public string BarrelId { get; init; }
    // public string Name { get; init; }
    // public Manufacturer Manufacturer { get; init; }
    // public float Damage { get; init; }
    // public float ProjectileSpeed { get; init; }
    // //rarity
    // //pistoltype
   // public float ProjectileType { get; init; } //its possible each manufacturer only has 1 aside from ECHO
   // public float ProjectileEffect { get; init; } //its possible this is only relevant for DELTA


    [SerializeField] private string barrelId;
    [SerializeField] private string displayName;
    [SerializeField] private Manufacturer manufacturer;
    [SerializeField] private float damage;
    [SerializeField] private float projectileSpeed;
    [SerializeField] private Rarity rarity;
    [SerializeField] private PistolType pistolType;
    [SerializeField] private Sprite sprite;

    public string BarrelId => barrelId;
    public string DisplayName => displayName;
    public Manufacturer Manufacturer => manufacturer;
    public float Damage => damage;
    public float ProjectileSpeed => projectileSpeed;
    public Rarity Rarity => rarity;
    public PistolType PistolType => pistolType;
    public Sprite Sprite => sprite;



}
}