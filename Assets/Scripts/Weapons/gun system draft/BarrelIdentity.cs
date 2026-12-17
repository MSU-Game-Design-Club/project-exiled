namespace ProjectExiled;
using Systen;
public class BarrelIdentity//add drop weight and generate barrel function
{
    public string BarrelId { get; init; }
    public string Name { get; init; }
    public Manufacturer Manufacturer { get; init; }
    public float Damage { get; init; }
    public float ProjectileSpeed { get; init; }
   // public float ProjectileType { get; init; } //its possible each manufacturer only has 1 aside from ECHO
   // public float ProjectileEffect { get; init; } //its possible this is only relevant for DELTA
}