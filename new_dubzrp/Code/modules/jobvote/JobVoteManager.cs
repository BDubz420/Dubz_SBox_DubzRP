using System;
using System.Collections.Generic;
using System.Linq;
using NewRP.Framework.Core;
using NewRP.Modules.Chat;
using NewRP.Modules.Jobs;
using NewRP.Modules.Player;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.JobVote;

public static class JobVoteManager
{
    private static readonly List<JobVoteSession> _activeVotes = new();

    public static IReadOnlyList<JobVoteSession> ActiveVotes => _activeVotes;

    public static event Action<JobVoteSession> OnVoteStarted;
    public static event Action<JobVoteSession> OnVoteEnded;
    public static event Action<JobVoteSession> OnVoteUpdated;

    private const float VoteDuration = 30f;
    private const float VoteCooldown = 60f;
    private static readonly Dictionary<long, float> _cooldowns = new();

    public static bool StartVote( PlayerComponent candidate, Job job, out string error )
    {
        error = null;

        if ( candidate == null || job == null )
        {
            error = "Invalid candidate or job.";
            return false;
        }

        if ( !job.RequiresVote )
        {
            error = "This job doesn't require a vote.";
            return false;
        }

        var steamId = candidate.Network?.Owner?.SteamId ?? 0;
        if ( steamId == 0 )
        {
            error = "Invalid player.";
            return false;
        }

        if ( _cooldowns.TryGetValue( steamId, out var cooldownUntil ) && Sandbox.Time.Now < cooldownUntil )
        {
            error = $"Vote on cooldown. Wait {(int)(cooldownUntil - Sandbox.Time.Now)}s.";
            return false;
        }

        if ( _activeVotes.Any( v => v.Candidate == candidate ) )
        {
            error = "This player already has an active vote.";
            return false;
        }

        var session = new JobVoteSession( candidate, job, VoteDuration );
        _activeVotes.Add( session );

        _cooldowns[steamId] = Sandbox.Time.Now + VoteCooldown;

        ChatManager.SendSystemMessage(
            $"VOTE: Should {candidate.PlayerName} become {job.Name}? Use /vote yes or /vote no",
            "#FBBF24"
        );

        OnVoteStarted?.Invoke( session );
        BootLog.Info( $"[JobVote] Vote started: {candidate.PlayerName} -> {job.Name}" );

        return true;
    }

    public static bool CastVote( PlayerComponent voter, bool yes )
    {
        var steamId = voter?.Network?.Owner?.SteamId ?? 0;
        if ( steamId == 0 ) return false;

        var activeVote = _activeVotes.FirstOrDefault();
        if ( activeVote == null )
        {
            NotificationManager.Warning( "No active vote." );
            return false;
        }

        if ( !activeVote.CastVote( steamId, yes ) )
        {
            NotificationManager.Warning( "You already voted." );
            return false;
        }

        NotificationManager.Info( $"Vote cast: {(yes ? "Yes" : "No")}" );
        OnVoteUpdated?.Invoke( activeVote );

        return true;
    }

    public static void Update()
    {
        for ( int i = _activeVotes.Count - 1; i >= 0; i-- )
        {
            var vote = _activeVotes[i];
            if ( !vote.IsExpired ) continue;

            _activeVotes.RemoveAt( i );

            if ( vote.HasPassed )
            {
                vote.Candidate?.Data?.RequestSetJob( vote.Job );
                ChatManager.SendSystemMessage(
                    $"VOTE PASSED: {vote.Candidate?.PlayerName} is now {vote.Job.Name} ({vote.YesCount}/{vote.TotalVotes})",
                    "#4ADE80"
                );
            }
            else
            {
                ChatManager.SendSystemMessage(
                    $"VOTE FAILED: {vote.Candidate?.PlayerName} was denied {vote.Job.Name} ({vote.YesCount}/{vote.TotalVotes})",
                    "#F87171"
                );
            }

            OnVoteEnded?.Invoke( vote );
        }
    }

    public static void Clear()
    {
        _activeVotes.Clear();
        _cooldowns.Clear();
    }
}
