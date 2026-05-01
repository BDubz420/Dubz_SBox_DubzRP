using Sandbox;
using Sandbox.UI;
using System.Linq;
using NewRP.Modules.JobVote;
using NewRP.Modules.Player;

namespace NewRP.UI;

public sealed class JobVotePanel : Panel
{
    private Panel _voteCard;
    private Label _titleLabel;
    private Label _timerLabel;
    private Label _countsLabel;
    private Panel _buttons;

    public JobVotePanel()
    {
        StyleSheet.Load( "/ui/jobvote/jobvote.scss" );
        AddClass( "jobvote-panel" );

        _voteCard = AddChild<Panel>( "vote-card" );
        _titleLabel = _voteCard.AddChild<Label>( "title" );
        _timerLabel = _voteCard.AddChild<Label>( "timer" );
        _countsLabel = _voteCard.AddChild<Label>( "counts" );

        _buttons = _voteCard.AddChild<Panel>( "buttons" );
        var yesBtn = _buttons.AddChild<Button>( "yes" );
        yesBtn.AddChild<Label>().Text = "Yes";
        yesBtn.AddEventListener( "onclick", () => CastVote( true ) );

        var noBtn = _buttons.AddChild<Button>( "no" );
        noBtn.AddChild<Label>().Text = "No";
        noBtn.AddEventListener( "onclick", () => CastVote( false ) );
    }

    public override void Tick()
    {
        base.Tick();

        JobVoteManager.Update();

        var vote = JobVoteManager.ActiveVotes.FirstOrDefault();
        SetClass( "visible", vote != null );

        if ( vote == null ) return;

        _titleLabel.Text = $"Should {vote.Candidate?.PlayerName} become {vote.Job?.Name}?";
        _timerLabel.Text = $"{(int)vote.TimeRemaining}s";
        _countsLabel.Text = $"Yes: {vote.YesCount} | No: {vote.NoCount}";
    }

    private void CastVote( bool yes )
    {
        var player = Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault( p => p.GameObject.Network.Owner == Connection.Local );

        if ( player != null )
            JobVoteManager.CastVote( player, yes );
    }
}
