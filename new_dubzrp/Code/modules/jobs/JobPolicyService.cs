using System.Linq;
using NewRP.Modules.Player;

namespace NewRP.Modules.Jobs;

public static class JobPolicyService
{
    public static bool CanBecome(PlayerComponent player, Job job, out string reason)
    {
        reason = null;

        if (player == null || job == null)
        {
            reason = "Invalid player or job";
            return false;
        }

        var data = player.Data;

        if (data == null)
        {
            reason = "Missing player data";
            return false;
        }

        if (data.CurrentJob?.Id == job.Id)
        {
            reason = "You already have this job";
            return false;
        }

        if (job.MaxPlayers > 0)
        {
            var count = PlayerModule.All.Count(p => p.Data.CurrentJob?.Id == job.Id);

            if (count >= job.MaxPlayers)
            {
                reason = "Job is full";
                return false;
            }
        }

        if (job.AdminOnly)
        {
            reason = "Admin only job";
            return false;
        }

        if (job.RequiresVote)
        {
            reason = "Requires vote";
            return false;
        }

        return true;
    }
}