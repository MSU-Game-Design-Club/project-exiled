namespace ProjectExiled
{
using System;
public enum PistolType
{
    Revolver,
    HandCannon,
    
}

public class Pistol : Gun
{
    public Pistol(Manufacturer barrel, Manufacturer magazine, Manufacturer grip)
    : base(barrel, magazine, grip)
        {}
    
}
}
