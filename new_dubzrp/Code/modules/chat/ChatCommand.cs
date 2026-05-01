using NewRP.Modules.Player;

namespace NewRP.Modules.Chat;

public abstract class ChatCommand
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public virtual string Usage => $"/{Name}";
    public virtual bool AdminOnly => false;

    public abstract void Execute( PlayerComponent caller, string[] args );
}
