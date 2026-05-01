using System;

namespace NewRP.Framework.Modules;

public abstract class GameModule
{
    public virtual string Id => GetType().Name;
    public virtual Type[] Dependencies => Array.Empty<Type>();

    public bool IsPreInitialized { get; private set; }
    public bool IsInitialized { get; private set; }
    public bool IsPostInitialized { get; private set; }
    public bool IsStarted { get; private set; }
    public bool IsPostStarted { get; private set; }

    internal void PreInitializeInternal()
    {
        if ( IsPreInitialized ) return;
        PreInitialize();
        IsPreInitialized = true;
    }

    internal void InitializeInternal()
    {
        if ( IsInitialized ) return;
        Initialize();
        IsInitialized = true;
    }

    internal void PostInitializeInternal()
    {
        if ( IsPostInitialized ) return;
        PostInitialize();
        IsPostInitialized = true;
    }

    internal void StartInternal()
    {
        if ( IsStarted ) return;
        Start();
        IsStarted = true;
    }

    internal void PostStartInternal()
    {
        if ( IsPostStarted ) return;
        PostStart();
        IsPostStarted = true;
    }

    internal void ShutdownInternal()
    {
        if ( !IsPreInitialized && !IsInitialized && !IsPostInitialized && !IsStarted && !IsPostStarted )
            return;

        Shutdown();

        IsPostStarted = false;
        IsStarted = false;
        IsPostInitialized = false;
        IsInitialized = false;
        IsPreInitialized = false;
    }

    protected virtual void PreInitialize() { }
    protected virtual void Initialize() { }
    protected virtual void PostInitialize() { }
    protected virtual void Start() { }
    protected virtual void PostStart() { }
    protected virtual void Shutdown() { }
}