using System;
using System.Collections.Generic;
using System.Linq;
using NewRP.Framework.Core;

namespace NewRP.Framework.Modules;

public static class ModuleManager
{
    private static readonly Dictionary<Type, GameModule> _modules = new();
    private static readonly List<Func<GameModule>> _factories = new();

    public static IReadOnlyCollection<GameModule> All => _modules.Values;

    public static void RegisterFactory( Func<GameModule> factory )
    {
        if ( factory is null )
            throw new ArgumentNullException( nameof(factory) );

        _factories.Add( factory );
    }

    public static void BuildModules()
    {
        BootLog.Stage( "BuildModules" );
        BootLog.Info( $"Factories: {_factories.Count}" );

        foreach ( var factory in _factories )
        {
            try
            {
                var module = factory();
                var type = module.GetType();

                if ( _modules.ContainsKey( type ) )
                    continue;

                _modules[type] = module;
                BootLog.Module( module.Id, "Registered" );
            }
            catch ( Exception ex )
            {
                BootLog.Exception( "Factory failed", ex );
            }
        }

        BootLog.Success( $"Total modules: {_modules.Count}" );
    }

    public static void Validate()
    {
        BootLog.Stage( "Validate" );

        if ( _modules.Count == 0 )
            throw new InvalidOperationException( "No modules registered." );

        foreach ( var module in _modules.Values )
        {
            foreach ( var dep in module.Dependencies )
            {
                if ( !_modules.ContainsKey( dep ) )
                    throw new InvalidOperationException(
                        $"{module.Id} missing dependency {dep.Name}"
                    );
            }
        }

        BootLog.Success( $"Validation complete. Modules: {_modules.Count}" );
    }

    public static void Boot()
    {
        Run( "PreInitialize", m => m.PreInitializeInternal() );
        Run( "Initialize", m => m.InitializeInternal() );
        Run( "PostInitialize", m => m.PostInitializeInternal() );
        Run( "Start", m => m.StartInternal() );
        Run( "PostStart", m => m.PostStartInternal() );
    }

    public static void Clear()
    {
        _modules.Clear();
        _factories.Clear();
    }

    private static void Run( string stage, Action<GameModule> action )
    {
        BootLog.Stage( stage );

        foreach ( var module in GetSorted() )
        {
            try
            {
                action( module );
                BootLog.Module( module.Id, stage );
            }
            catch ( Exception ex )
            {
                BootLog.ModuleError( module.Id, ex );
                throw;
            }
        }
    }

    private static List<GameModule> GetSorted()
    {
        var result = new List<GameModule>();
        var visited = new HashSet<Type>();

        foreach ( var type in _modules.Keys )
            Visit( type, result, visited );

        return result;
    }

    private static void Visit( Type type, List<GameModule> list, HashSet<Type> visited )
    {
        if ( visited.Contains( type ) )
            return;

        visited.Add( type );

        var module = _modules[type];

        foreach ( var dep in module.Dependencies )
        {
            if ( _modules.ContainsKey( dep ) )
                Visit( dep, list, visited );
        }

        list.Add( module );
    }

    public static T Get<T>() where T : GameModule
    {
        foreach ( var module in _modules.Values )
        {
            if ( module is T typed )
                return typed;
        }

        return null;
    }
}