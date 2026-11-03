#nullable disable

using System;
using System.Collections.Generic;
using System.IO;

public class CanonicalMapDatabase
{
    public static Dictionary<string, SystemInfo> Systems { get; private set; }

    static CanonicalMapDatabase()
    {
        Systems = new Dictionary<string, SystemInfo>();

        // Load data from map files
        LoadMapData("rules\\map_01_stellar_display_legend.txt");
        LoadMapData("rules\\map_02_worlds_by_hex_cols_07-12.txt");
        LoadMapData("rules\\map_03_worlds_by_hex_cols_13-17.txt");
        LoadMapData("rules\\map_04_worlds_by_hex_cols_18-23.txt");
        LoadMapData("rules\\map_05_worlds_by_hex_cols_24-28.txt");
        LoadMapData("rules\\map_06_worlds_by_hex_cols_29-32.txt");
        LoadMapData("rules\\map_07_world_master_A-K.txt");
        LoadMapData("rules\\map_08_world_master_L-Z.txt");
    }

    private static void LoadMapData(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (line.StartsWith("#") || string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 10)
                continue;

            string hex = parts[0];
            string name = parts[1];
            string starport = parts[3];
            string disc = parts[4];
            string water = parts[5];
            string gasGiant = parts[6];
            string bases = parts[7];

            Systems[hex] = new SystemInfo
            {
                Hex = hex,
                Name = name,
                Starport = starport,
                Disc = disc,
                Water = water,
                GasGiant = gasGiant,
                Bases = bases
            };
        }
    }
}

public class SystemInfo
{
    public string Hex { get; set; }
    public string Name { get; set; }
    public string Starport { get; set; }
    public string Disc { get; set; }
    public string Water { get; set; }
    public string GasGiant { get; set; }
    public string Bases { get; set; }
}
