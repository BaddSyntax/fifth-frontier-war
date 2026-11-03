#nullable disable

using System;
using System.Collections.Generic;

public class CounterModel
{
    public Dictionary<string, string> ImperialCounters { get; private set; }
    public Dictionary<string, string> ZhodaniCounters { get; private set; }

    public CounterModel()
    {
        ImperialCounters = new Dictionary<string, string>();
        ZhodaniCounters = new Dictionary<string, string>();

        // Initialize Imperial counters based on the order of battle chart
        InitializeImperialCounters();
        // Initialize Zhodani counters based on the order of battle chart
        InitializeZhodaniCounters();
    }

    private void InitializeImperialCounters()
    {
        // Example initialization, replace with actual data from the order of battle chart
        ImperialCounters.Add("S1F r03c08", "Battle Squadron");
        ImperialCounters.Add("S1F r04c09", "Cruiser Squadron");
        // Add more counters as needed
    }

    private void InitializeZhodaniCounters()
    {
        // Example initialization, replace with actual data from the order of battle chart
        ZhodaniCounters.Add("S2F r05c10", "Battle Squadron");
        ZhodaniCounters.Add("S2F r06c11", "Cruiser Squadron");
        // Add more counters as needed
    }
}
