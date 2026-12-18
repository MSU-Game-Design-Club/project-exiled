namespace ProjectExiled
{
using System;
public class HandCannon : Pistol
{
    public HandCannon(Manufacturer barrel, Manufacturer magazine, Manufacturer grip)
    : base(barrel, magazine, grip)
    {}
}
}