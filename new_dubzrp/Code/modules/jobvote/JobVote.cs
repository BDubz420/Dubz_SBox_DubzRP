using System;
using System.Collections.Generic;
using System.Linq;
using NewRP.Modules.Jobs;
using NewRP.Modules.Player;

namespace NewRP.Modules.JobVote;

public sealed class JobVoteSession
{
    public string Id { get; }
    public PlayerComponent Candidate { get; }
    public Job Job { get; }
    public float StartedAt { get; }
    public float Duration { get; }

    private readonly HashSet<long> _yesVotes = new();
    private readonly HashSet<long> _noVotes = new();

    public int YesCount => _yesVotes.Count;
    public int NoCount => _noVotes.Count;
    public int TotalVotes => YesCount + NoCount;
    public bool IsExpired => Sandbox.Time.Now - StartedAt > Duration;
    public float TimeRemaining => Duration - (Sandbox.Time.Now - StartedAt);

    public bool HasPassed
    {
        get
        {
            if ( TotalVotes == 0 ) return false;
            return (float)YesCount / TotalVotes > 0.5f;
        }
    }

    public JobVoteSession( PlayerComponent candidate, Job job, float duration = 30f )
    {
        Id = Guid.NewGuid().ToString( "N" )[..8];
        Candidate = candidate;
        Job = job;
        StartedAt = Sandbox.Time.Now;
        Duration = duration;
    }

    public bool CastVote( long steamId, bool yes )
    {
        if ( _yesVotes.Contains( steamId ) || _noVotes.Contains( steamId ) )
            return false;

        if ( yes )
            _yesVotes.Add( steamId );
        else
            _noVotes.Add( steamId );

        return true;
    }

    public bool HasVoted( long steamId )
    {
        return _yesVotes.Contains( steamId ) || _noVotes.Contains( steamId );
    }
}
