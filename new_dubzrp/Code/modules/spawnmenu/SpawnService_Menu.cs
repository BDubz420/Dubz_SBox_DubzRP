using Sandbox;
using NewRP.Framework.Core;
using NewRP.Modules.Notifications;

namespace NewRP.Modules.SpawnMenu;

public static class PropSpawner
{
    public static GameObject SpawnProp( Scene scene, string modelPath, Vector3 position, Rotation rotation )
    {
        if ( scene == null || string.IsNullOrEmpty( modelPath ) )
            return null;

        var go = scene.CreateObject();
        go.WorldPosition = position;
        go.WorldRotation = rotation;

        var model = go.Components.Create<ModelRenderer>();
        model.Model = Model.Load( modelPath );

        var body = go.Components.Create<Rigidbody>();
        var collider = go.Components.Create<ModelCollider>();
        collider.Model = model.Model;

        go.Tags.Add( "prop" );
        go.Tags.Add( "spawned" );

        go.NetworkSpawn();

        BootLog.Info( $"[SpawnMenu] Spawned prop: {modelPath}" );
        NotificationManager.Info( "Prop spawned" );

        return go;
    }

    public static void RemoveProp( GameObject go )
    {
        if ( go == null ) return;

        if ( !go.Tags.Has( "spawned" ) )
        {
            NotificationManager.Warning( "Can only remove spawned props" );
            return;
        }

        go.Destroy();
        NotificationManager.Info( "Prop removed" );
    }
}
