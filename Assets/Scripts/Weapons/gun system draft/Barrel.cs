namespace ProjectExiled;
using System;
public class Barrel
{
    public string BarrelId { get; set; }
    public Manufacturer Manufacturer { get; set; }

    public Barrel(string barrelId)
    {
        BarrelId = barrelId;
    }
    private string barrelId;
    private Manufacturer manufacturer;
    private string name;
}
