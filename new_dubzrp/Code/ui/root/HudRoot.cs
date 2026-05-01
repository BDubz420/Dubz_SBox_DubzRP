using Sandbox;
using Sandbox.UI;

namespace NewRP.UI;

[Title( "UI Root" )]
public sealed class UIRoot : PanelComponent
{
    protected override void OnStart()
    {
        if ( !Networking.IsClient && !Networking.IsHost )
            return;

        if ( Panel == null )
        {
            Log.Error( "[UI] Root panel is null" );
            return;
        }

        Panel.Style.Width = Length.Percent( 100 );
        Panel.Style.Height = Length.Percent( 100 );

        UIRegistry.Reset();
        UIRegistry.Initialize( Panel );

        Log.Info( "[UI] Root initialized" );
    }
}
