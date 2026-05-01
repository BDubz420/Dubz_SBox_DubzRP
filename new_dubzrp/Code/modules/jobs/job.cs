namespace NewRP.Modules.Jobs;

public class Job
{
    public string Id { get; }
    public string Name { get; }
    public string PrefabId { get; }
    public int Salary { get; }
    public string AccentColorHex { get; }

    public int MaxPlayers { get; }
    public bool AdminOnly { get; }
    public bool RequiresVote { get; }

    public Job(
        string id,
        string name,
        string prefabId,
        int salary,
        string accentColorHex = null,
        int maxPlayers = 0,
        bool adminOnly = false,
        bool requiresVote = false
    )
    {
        Id = id;
        Name = name;
        PrefabId = prefabId;
        Salary = salary;
        AccentColorHex = accentColorHex;
        MaxPlayers = maxPlayers;
        AdminOnly = adminOnly;
        RequiresVote = requiresVote;
    }

    public override string ToString()
    {
        return Name;
    }
}