using System;
using NewRP.Modules.Player;

namespace NewRP.Modules.Chat.Commands;

public sealed class RollCommand : ChatCommand
{
    public override string Name => "roll";
    public override string Description => "Roll a random number (1-100 or custom)";
    public override string Usage => "/roll [max]";

    private static readonly Random _random = new();

    public override void Execute( PlayerComponent caller, string[] args )
    {
        int max = 100;

        if ( args.Length > 0 && int.TryParse( args[0], out int parsed ) && parsed > 1 )
            max = parsed;

        int result = _random.Next( 1, max + 1 );
        var name = caller?.Network?.Owner?.DisplayName ?? caller?.PlayerName ?? "Player";

        ChatManager.SendSystemMessage( $"{name} rolled {result} (1-{max})", "#FBBF24" );
    }
}
