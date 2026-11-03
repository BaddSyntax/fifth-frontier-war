using System;

class Program
{
    static void Main(string[] args)
    {
        var database = CanonicalMapDatabase.Systems;
        foreach (var system in database.Values)
        {
            Console.WriteLine($"Hex: {system.Hex}, Name: {system.Name}, Starport: {system.Starport}, Disc: {system.Disc}, Water: {system.Water}, GasGiant: {system.GasGiant}, Bases: {system.Bases}");
        }
    }
}
