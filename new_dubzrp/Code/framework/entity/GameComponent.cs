using Sandbox;

namespace NewRP.Framework.Entities;

public abstract class GameComponent : Component
{
    protected T Get<T>() where T : Component
    {
        return Components.Get<T>();
    }

    protected bool TryGet<T>( out T component ) where T : Component
    {
        component = Components.Get<T>();
        return component is not null;
    }
}