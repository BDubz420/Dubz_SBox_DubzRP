using System.Collections.Generic;

namespace NewRP.Modules.Jobs;

public static class JobRegistry
{
    private static readonly Dictionary<string, Job> _jobs = new();

    public static IEnumerable<Job> All => _jobs.Values;

    public static void Register(Job job)
    {
        if (job == null)
            return;

        _jobs[job.Id] = job;
    }

    public static Job Get(string id)
    {
        return _jobs.TryGetValue(id, out var job) ? job : null;
    }

    public static void Clear()
    {
        _jobs.Clear();
    }
}