using System.Collections.Generic;

public class GameState
{
    public static GameState Instance { get; } = new GameState();

    // Decisions preses
    private readonly HashSet<string> flags = new();

    public void SetFlag(string flag) => flags.Add(flag);
    public bool HasFlag(string flag) => flags.Contains(flag);
}

// Amdós mètodes es poden utilitzar tant a Ink com a C#, així que les decisions poden tenir repercusió
// tant als diàlegs com a la lògica del propi joc, per exemple:
// if (GameState.Instance.HasFlag("saved_village")) OpenVillageGate();